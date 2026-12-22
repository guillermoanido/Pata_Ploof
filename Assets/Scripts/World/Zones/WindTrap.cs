using System;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class WindTrap : WindZone2D, ISleepable
    {
        const float ShortestCycle = 0.1f;

        const float KickGrace = 0.2f;

        const float NotArmed = -1f;

        const float Half = 0.5f;

        const float StrongPush = 6f;

        const float RiskyTumbleScale = 0.5f;

        const float TurbineRampup = 60f;
        const float TurbineGroundScale = 0.6f;

        const float StreaksAlivePerSquareBox = 1.5f;

        static readonly Vector2 TurbinePush = new Vector2(12f, 0f);

        [Header("Turbine")]
        [Tooltip("Seconds it sits shut between blasts, including the Shutter Travel warning.")]
        [Min(0f)] public float shutSeconds = 2.5f;

        [Tooltip("Seconds it blows at full strength.")]
        [Min(0f)] public float openSeconds = 1.25f;

        [Tooltip("Seconds of warning before it blows, taken from the shut time. 0 gives no " +
                 "warning.")]
        [Min(0f)] public float shutterTravel = 0.6f;

        [Tooltip("Where in the cycle it starts, from 0 to 1. Stagger traps with 0, 0.33 and " +
                 "0.66.")]
        [Range(0f, 1f)] public float phase = 0f;

        [Header("Blast")]
        [Tooltip("One-off push when the blast starts, in boxes per second, for a wizard already " +
                 "inside. Turns with the object.")]
        public Vector2 kick = new Vector2(7f, 0f);

        [Tooltip("Seconds the wizard cannot steer after the kick.")]
        [Min(0f)] public float kickLockout = 0.15f;

        [Tooltip("Also sends the wizard tumbling.")]
        public bool tumbles = false;

        [Tooltip("Fraction of the push felt by a tumbling wizard. Keep it low; above about 0.25 " +
                 "it flings them out of the level.")]
        [Range(0f, 1f)] public float tumbleScale = 0.25f;

        [Header("Look")]
        [Tooltip("Child shown while the trap is shut. Never the trap itself.")]
        public GameObject shutLook;

        [Tooltip("Child shown during Shutter Travel; its clip restarts each time.")]
        public GameObject warningLook;

        [Tooltip("Child shown while the trap blows. Size the trigger collider to where the wind " +
                 "reaches.")]
        public GameObject blowingLook;

        [Header("Telekinesis")]
        [Tooltip("Telekinesis can hold this trap shut. Untick for a trap that must always blow.")]
        public bool canSleep = true;

        [Tooltip("Child shown while Telekinesis holds the trap shut. Empty looks the same " +
                 "asleep.")]
        public GameObject asleepLook;

        [NonSerialized] float clock;
        [NonSerialized] float armedUntil = NotArmed;
        [NonSerialized] bool wasOpen;
        [NonSerialized] float asleepUntil;

        [NonSerialized] bool isShowingWarning;
        [NonSerialized] bool isShowingBlowing;

        public bool IsAsleep => Time.time < asleepUntil;

        public bool CanSleepNow => canSleep && !IsAsleep;

        float CycleLength =>
            Mathf.Max(ShortestCycle, Mathf.Max(0f, shutSeconds) + Mathf.Max(0f, openSeconds));

        float TimeIntoCycle => Mathf.Repeat(clock + phase * CycleLength, CycleLength);

        bool IsOpen => TimeIntoCycle >= Mathf.Max(0f, shutSeconds);

        bool IsWindingUp => !IsOpen && WindUp > 0f;

        bool HasStrongPush => push.sqrMagnitude > StrongPush * StrongPush;

        float Travel => Mathf.Clamp(shutterTravel, 0f, Mathf.Max(0f, shutSeconds) * Half);

        float Openness
        {
            get
            {
                float shut = Mathf.Max(0f, shutSeconds);

                if (shut <= 0f)
                    return 1f;

                float now = TimeIntoCycle;

                if (now >= shut)
                    return 1f;

                float travel = Travel;

                if (travel <= 0f)
                    return 0f;

                if (now < travel)
                    return 1f - now / travel;

                if (now >= shut - travel)
                    return (now - (shut - travel)) / travel;

                return 0f;
            }
        }

        float WindUp
        {
            get
            {
                float shut = Mathf.Max(0f, shutSeconds);

                if (shut <= 0f)
                    return 1f;

                float now = TimeIntoCycle;

                if (now >= shut)
                    return 1f;

                float travel = Travel;

                if (travel <= 0f || now < shut - travel)
                    return 0f;

                return (now - (shut - travel)) / travel;
            }
        }

        protected override void Reset()
        {
            base.Reset();

            push = TurbinePush;
            rampup = TurbineRampup;
            groundScale = TurbineGroundScale;

            affectsOnStaff = false;

            affectsRagdolled = true;
        }

        void OnValidate() => Validate();

        protected override void Awake()
        {
            base.Awake();
            Validate();
            SwitchLooks(IsWindingUp, IsOpen);
            ShowLook(asleepLook, false);
        }

        void Update()
        {
            AdvanceTheCycle();
            ShowTheRightLook();
        }

        public bool TrySleep(float seconds)
        {
            if (!canSleep || seconds <= 0f)
                return false;

            asleepUntil = Time.time + seconds;

            ShowLook(asleepLook, true);
            CancelInvoke(nameof(WakeUp));
            Invoke(nameof(WakeUp), seconds);
            return true;
        }

        protected override void OnPlayerInside(PlayerCharacter wizard, float fixedDeltaTime)
        {
            if (!CanBlowOn(wizard))
                return;

            float openness = Openness;

            if (openness <= 0f)
                return;

            PlayerLogic logic = wizard.Logic;
            bool isTumbling = logic.State == PlayerState.Ragdoll;

            float strength = openness * (isTumbling ? tumbleScale : 1f);

            logic.Push(WorldPush * strength, rampup, groundScale);

            if (openness < 1f || isTumbling || clock > armedUntil)
                return;

            armedUntil = NotArmed;
            Blast(logic);
        }

        protected override float CountStreaksPerSecond(float squareBoxes, float lifetime) =>
            squareBoxes * StreaksAlivePerSquareBox / lifetime;

        void Validate()
        {
            shutSeconds = Mathf.Max(0f, shutSeconds);
            openSeconds = Mathf.Max(0f, openSeconds);
            shutterTravel = Mathf.Max(0f, shutterTravel);

            WarnAboutSettingsLeftAtZero();
            WarnAboutTheShutterTravel();
            WarnAboutTumblingWizards();
            WarnAboutLooksThatSwitchTheTrapOff();
        }

        void WarnAboutSettingsLeftAtZero()
        {
            if (shutSeconds <= 0f && openSeconds <= 0f)
                Debug.LogWarning("WindTrap has no shut or open time, so it blows forever.",
                                 this);

            if (push.sqrMagnitude < Epsilon && kick.sqrMagnitude < Epsilon)
                Debug.LogWarning("WindTrap has no push and no kick, so it does nothing.", this);
        }

        void WarnAboutTheShutterTravel()
        {
            if (shutSeconds > 0f && shutterTravel <= 0f)
                Debug.LogWarning("WindTrap has no Shutter Travel, so it gives no warning.",
                                 this);

            if (shutterTravel > shutSeconds * Half && shutSeconds > 0f)
                Debug.LogWarning("WindTrap's Shutter Travel is over half its shut time and " +
                                 "is clamped.", this);
        }

        void WarnAboutTumblingWizards()
        {
            if (affectsRagdolled && tumbleScale > RiskyTumbleScale && HasStrongPush)
                Debug.LogWarning("WindTrap's strong push reaches tumbling wizards and can fling " +
                                 "them out of the level. Lower Tumble Scale.", this);
        }

        void WarnAboutLooksThatSwitchTheTrapOff()
        {
            if (WouldSwitchItselfOff(shutLook) || WouldSwitchItselfOff(warningLook) ||
                WouldSwitchItselfOff(blowingLook))
                Debug.LogWarning("WindTrap has a look that is the trap or its parent; use a " +
                                 "child object.", this);
        }

        void AdvanceTheCycle()
        {
            if (IsAsleep)
                HoldShut();
            else
                clock += Time.deltaTime;

            bool isOpenNow = IsOpen;

            if (isOpenNow && !wasOpen)
                armedUntil = clock + KickGrace;

            wasOpen = isOpenNow;
        }

        void HoldShut() => clock = Travel + CycleLength * (1f - phase);

        void ShowTheRightLook()
        {
            bool isWarning = IsWindingUp;
            bool isBlowing = IsOpen;

            if (isWarning != isShowingWarning || isBlowing != isShowingBlowing)
                SwitchLooks(isWarning, isBlowing);
        }

        void SwitchLooks(bool isWarning, bool isBlowing)
        {
            isShowingWarning = isWarning;
            isShowingBlowing = isBlowing;

            ShowLook(shutLook, !isWarning && !isBlowing);
            ShowLook(warningLook, isWarning);
            ShowLook(blowingLook, isBlowing);
            ShowStreaks(isBlowing);
        }

        void ShowStreaks(bool isBlowing)
        {
            if (streaks == null)
                return;

            if (isBlowing)
                streaks.Play();
            else
                streaks.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void Blast(PlayerLogic wizard)
        {
            if (tumbles)
            {
                wizard.TryTrip();
                wizard.Impact();
            }

            wizard.Shove(TurnWithThisObject(kick), kickLockout);
        }

        void WakeUp() => ShowLook(asleepLook, false);
    }
}
