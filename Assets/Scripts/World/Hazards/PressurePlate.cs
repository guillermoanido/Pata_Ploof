using System;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.Events;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Collider2D))]
    [DefaultExecutionOrder(RunAfterTheWizard)]
    public class PressurePlate : MonoBehaviour, ISleepable
    {
        const int RunAfterTheWizard = 1;

        const float ReachBelowTheFeet = 0.1f;

        [Header("Launch")]
        [Tooltip("How high it throws the wizard, in boxes; above 3 the landing costs hearts.")]
        [Min(0f)] [SerializeField] float launchHeight = 3f;

        [Tooltip("Sideways speed added to the throw, in boxes per second; positive is right.")]
        [SerializeField] float sidewaysPush = 0f;

        [Tooltip("Also sends the wizard tumbling, so they cannot steer until they get up.")]
        [SerializeField] bool tumbles = false;

        [Header("Timing")]
        [Tooltip("Seconds the wizard must stand on the plate before it throws them; 0 throws at " +
                 "once.")]
        [Min(0f)] [SerializeField] float secondsToLaunch = 1f;

        [Tooltip("Seconds after a throw before it can count again.")]
        [Min(0f)] [SerializeField] float rearmSeconds = 0.5f;

        [Header("Look")]
        [Tooltip("Child shown while nobody stands on the plate, never the plate itself or a " +
                 "parent.")]
        [SerializeField] GameObject idleLook;

        [Tooltip("Child shown while the plate counts down; its clip restarts each time.")]
        [SerializeField] GameObject pressedLook;

        [Tooltip("Child shown for Rearm Seconds after a throw; empty for none.")]
        [SerializeField] GameObject launchedLook;

        [Header("Telekinesis")]
        [Tooltip("Telekinesis can jam this plate so it does not throw.")]
        [SerializeField] bool canSleep = true;

        [Tooltip("Child shown while Telekinesis holds the plate jammed; empty looks the same " +
                 "asleep.")]
        [SerializeField] GameObject asleepLook;

        [Header("Events")]
        [Tooltip("Runs each time the plate throws the wizard, for a sound or a puff.")]
        [SerializeField] UnityEvent onLaunched = new UnityEvent();

        [NonSerialized] Collider2D hitbox;
        [NonSerialized] float secondsStoodOn;
        [NonSerialized] float readyAt;
        [NonSerialized] float asleepUntil;
        [NonSerialized] PlateLook shownLook = PlateLook.Idle;

        public bool IsAsleep => Time.time < asleepUntil;

        public bool CanSleepNow => canSleep && !IsAsleep;

        bool IsRearming => Time.time < readyAt;

        void Reset()
        {
            var shape = GetComponent<Collider2D>();

            if (shape != null)
                shape.isTrigger = true;
        }

        void OnValidate()
        {
            if (Looks.WouldSwitchOff(this, idleLook) || Looks.WouldSwitchOff(this, pressedLook) ||
                Looks.WouldSwitchOff(this, launchedLook))
                Debug.LogWarning($"{name}: a look is the plate or its parent; use a child " +
                                 "object.", this);
        }

        void Awake()
        {
            hitbox = GetComponent<Collider2D>();
            SwitchTheLooks();
            Looks.Show(asleepLook, false);
        }

        void FixedUpdate()
        {
            if (IsRearming && !IsAsleep)
                return;

            PlayerCharacter wizard = PlayerCharacter.Instance;

            if (IsAsleep || !IsStoodOnBy(wizard))
                PopBackUp();
            else
                CountDownToLaunch(wizard);
        }

        public bool TrySleep(float seconds)
        {
            if (!canSleep || seconds <= 0f)
                return false;

            asleepUntil = Time.time + seconds;

            Looks.Show(asleepLook, true);
            CancelInvoke(nameof(WakeUp));
            Invoke(nameof(WakeUp), seconds);
            return true;
        }

        bool IsStoodOnBy(PlayerCharacter wizard)
        {
            if (wizard == null || wizard.Hitbox == null || hitbox == null || !hitbox.enabled)
                return false;

            PlayerLogic logic = wizard.Logic;

            if (!logic.health.IsAlive || logic.State != PlayerState.Normal)
                return false;

            return logic.movement.IsGrounded && IsTouching(hitbox.bounds, wizard.Hitbox.bounds);
        }

        static bool IsTouching(Bounds plate, Bounds body) =>
            body.min.x <= plate.max.x && body.max.x >= plate.min.x &&
            body.max.y >= plate.min.y && body.min.y - plate.max.y <= ReachBelowTheFeet;

        void CountDownToLaunch(PlayerCharacter wizard)
        {
            secondsStoodOn += Time.fixedDeltaTime;

            if (secondsStoodOn >= secondsToLaunch)
                LaunchTheWizard(wizard.Logic);
            else
                ShowTheRightLook(PlateLook.Pressed);
        }

        void LaunchTheWizard(PlayerLogic wizard)
        {
            secondsStoodOn = 0f;
            readyAt = Time.time + rearmSeconds;
            ShowTheRightLook(PlateLook.Launched);

            if (tumbles)
            {
                wizard.TryTrip();
                wizard.Impact();
            }

            wizard.TryBounce(launchHeight, sidewaysPush, true);
            onLaunched.Invoke();
        }

        void PopBackUp()
        {
            secondsStoodOn = 0f;
            ShowTheRightLook(PlateLook.Idle);
        }

        void ShowTheRightLook(PlateLook look)
        {
            if (look == shownLook)
                return;

            shownLook = look;
            SwitchTheLooks();
        }

        void SwitchTheLooks()
        {
            Looks.Show(idleLook, shownLook == PlateLook.Idle);
            Looks.Show(pressedLook, shownLook == PlateLook.Pressed);
            Looks.Show(launchedLook, shownLook == PlateLook.Launched);
        }

        void WakeUp() => Looks.Show(asleepLook, false);

        enum PlateLook
        {
            Idle,
            Pressed,
            Launched,
        }
    }
}
