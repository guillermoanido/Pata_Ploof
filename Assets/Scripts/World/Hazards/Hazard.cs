using System;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class Hazard : Zone, ISleepable
    {
        protected const float RunningOnly = 3f;

        const float StandingStill = 0.1f;

        [Header("Hazard")]
        [Tooltip("Makes the collider a trigger on Awake so the wizard passes through. If " +
                 "unticked, keep it off the Hazard layer.")]
        public bool passThrough = true;

        [Tooltip("Fires only above this sideways speed, in boxes per second. Keep it below the " +
                 "run speed. 0 always fires.")]
        [Min(0f)] public float minimumSpeed = 0f;

        [Tooltip("Seconds before it can catch the wizard again.")]
        [Min(0f)] public float rearmDelay = 0.5f;

        [Tooltip("Fires on every step the wizard is inside, not only on the way in. On for " +
                 "places like stairs.")]
        public bool everyStep = false;

        [Tooltip("Hearts taken on contact. 0 for hazards that only shove you around.")]
        [Min(0)] public int damage = 0;

        [Tooltip("A wizard walking across passes untouched. Standing still on it still hurts.")]
        public bool ignoresWalking = false;

        [Header("Hit Look")]
        [Tooltip("Child shown while the hazard waits, hidden while the Hit Look plays. Empty for " +
                 "none.")]
        public GameObject idleLook;

        [Tooltip("Child switched on for Hit Seconds on each hit; its clip restarts each time. " +
                 "Empty for none.")]
        public GameObject hitLook;

        [Tooltip("How long the Hit Look shows after each hit, in seconds.")]
        [Min(0f)] public float hitSeconds = 0.5f;

        [Header("Telekinesis")]
        [Tooltip("Telekinesis can put this to sleep for a few seconds. Untick for things that " +
                 "just lie there or must always work.")]
        public bool canSleep = true;

        [Tooltip("Child shown while Telekinesis holds this asleep. Empty looks the same asleep.")]
        public GameObject asleepLook;

        [NonSerialized] float readyAt;
        [NonSerialized] float asleepUntil;

        public bool IsAsleep => Time.time < asleepUntil;

        public bool CanSleepNow => canSleep && !IsAsleep;

        protected virtual bool IsDangerousNow => true;

        protected override bool IsContinuous => everyStep;

        protected virtual void Awake()
        {
            var hitbox = GetComponent<Collider2D>();

            if (hitbox != null)
                hitbox.isTrigger = passThrough;

            ShowLook(asleepLook, false);
        }

        public void Disarm(float seconds) => readyAt = Time.time + Mathf.Max(0f, seconds);

        public bool TrySleep(float seconds)
        {
            if (!canSleep || seconds <= 0f)
                return false;

            asleepUntil = Time.time + seconds;
            readyAt = Mathf.Max(readyAt, asleepUntil);

            ShowLook(asleepLook, true);
            CancelInvoke(nameof(WakeUp));
            Invoke(nameof(WakeUp), seconds);
            return true;
        }

        protected virtual void Affect(PlayerLogic wizard) { }

        protected sealed override void OnPlayerEntered(PlayerCharacter wizard) => Catch(wizard);

        protected override void OnPlayerInside(PlayerCharacter wizard, float fixedDeltaTime) =>
            Catch(wizard);

        void Catch(PlayerCharacter wizard)
        {
            if (!IsReadyToCatch(wizard))
                return;

            readyAt = Time.time + rearmDelay;

            Affect(wizard.Logic);
            wizard.Logic.Impact();
            PlayTheHitLook();

            if (damage > 0)
                wizard.Logic.Hurt(damage, name);
        }

        void PlayTheHitLook()
        {
            if (hitLook == null)
                return;

            CancelInvoke(nameof(ShowTheIdleLook));
            hitLook.SetActive(false);
            SwitchHitLook(true);
            Invoke(nameof(ShowTheIdleLook), hitSeconds);
        }

        void ShowTheIdleLook() => SwitchHitLook(false);

        void WakeUp() => ShowLook(asleepLook, false);

        void SwitchHitLook(bool isHit)
        {
            ShowLook(idleLook, !isHit);
            ShowLook(hitLook, isHit);
        }

        bool IsReadyToCatch(PlayerCharacter wizard)
        {
            if (Time.time < readyAt || !IsDangerousNow || !CanAffect(wizard))
                return false;

            if (damage > 0 && !wizard.Logic.CanBeHurt)
                return false;

            if (wizard.Logic.movement.ApproachSpeed < minimumSpeed)
                return false;

            return !ignoresWalking || !IsWalkingAcross(wizard);
        }

        static bool IsWalkingAcross(PlayerCharacter wizard)
        {
            PlayerLogic logic = wizard.Logic;

            return logic.Steering.IsWalking && logic.movement.IsGrounded &&
                   logic.movement.ApproachSpeed > StandingStill;
        }
    }
}
