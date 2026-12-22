using System;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.Events;

namespace FallingWizard.World
{
    public class Hazard : Zone, ISleepable
    {
        protected const float RunningOnly = 3f;

        const int MostDamage = 3;

        const float StandingStill = 0.1f;

        const float LongestHitLook = 3f;

        [Header("Contact")]
        [Tooltip("Fires only above this sideways speed, in boxes per second; 0 always fires.")]
        [Min(0f)] [SerializeField] protected float minimumSpeed = 0f;

        [Tooltip("A wizard walking across passes untouched, but standing still on it still " +
                 "counts.")]
        [SerializeField] bool ignoresWalking = false;

        [Tooltip("Fires on every step the wizard is inside, not only on the way in.")]
        [SerializeField] bool everyStep = false;

        [Tooltip("Seconds before it can catch the wizard again.")]
        [Min(0f)] [SerializeField] protected float rearmDelay = 0.5f;

        [Header("Damage")]
        [Tooltip("Hearts taken on contact; 0 for hazards that only shove the wizard around.")]
        [Range(0, MostDamage)] [SerializeField] protected int damage = 0;

        [Header("Hit Look")]
        [Tooltip("Child shown while the hazard waits and hidden while the Hit Look plays.")]
        [SerializeField] GameObject idleLook;

        [Tooltip("Child switched on for Hit Seconds on each hit; its clip restarts each time.")]
        [SerializeField] GameObject hitLook;

        [Tooltip("How long the Hit Look shows after each hit, in seconds.")]
        [Range(0f, LongestHitLook)] [SerializeField] float hitSeconds = 0.5f;

        [Header("Telekinesis")]
        [Tooltip("Telekinesis can put this to sleep for a few seconds.")]
        [SerializeField] bool canSleep = true;

        [Tooltip("Child shown while Telekinesis holds this asleep; empty looks the same asleep.")]
        [SerializeField] GameObject asleepLook;

        [Header("Events")]
        [Tooltip("Runs each time this catches the wizard, for a sound or a shake.")]
        [SerializeField] UnityEvent onHit = new UnityEvent();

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
                hitbox.isTrigger = true;

            Looks.Show(asleepLook, false);
        }

        public void Disarm(float seconds) => readyAt = Time.time + Mathf.Max(0f, seconds);

        public bool TrySleep(float seconds)
        {
            if (!canSleep || seconds <= 0f)
                return false;

            asleepUntil = Time.time + seconds;
            readyAt = Mathf.Max(readyAt, asleepUntil);

            Looks.Show(asleepLook, true);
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
            onHit.Invoke();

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

        void WakeUp() => Looks.Show(asleepLook, false);

        void SwitchHitLook(bool isHit)
        {
            Looks.Show(idleLook, !isHit);
            Looks.Show(hitLook, isHit);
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
