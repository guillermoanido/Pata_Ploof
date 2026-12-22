using System.Collections;
using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace FallingWizard.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerCharacter : MonoBehaviour
    {
        const string ArtObjectName = "Visual";

        const string HurtboxObjectName = "Hurtbox";

        [Header("Body")]
        [Tooltip("Gravity Reset writes onto the Rigidbody2D; all fall, bounce and throw tuning assumes 3.")]
        [Min(PlayerLogic.Movement.MinGravityScale)] public float gravityScale = 3f;

        [Header("Stick Feel")]
        [Tooltip("Stick tilt needed before looking up or down counts; raise it if a stick drifts.")]
        [Range(0f, 1f)] public float lookThreshold = 0.5f;

        [Tooltip("Seconds down must be held before the camera drops to look ahead.")]
        [Min(0f)] public float lookHoldSeconds = 0.4f;

        [Header("Death")]
        [Tooltip("Seconds between running out of hearts and the death message.")]
        [Min(0f)] public float secondsBeforeDeathMessage = 2.5f;

        [Tooltip("Seconds the wizard hangs frozen on dying, before the hop; match the Death clip.")]
        [Min(0f)] public float deathPauseSeconds = 0.5f;

        [Tooltip("Speed of the death hop, in boxes per second; the wizard then falls off the screen.")]
        [Min(0f)] public float deathHopSpeed = 12f;

        [Header("Health")]
        [Tooltip("Hearts every run starts with, before Heart Upgrades.")]
        [Min(1)] public int startingHealth = 4;

        [Header("Staves")]
        [Tooltip("One staff per rank, weakest first; only the current rank's is switched on. " +
                 "Empty uses the child Staff objects in hierarchy order.")]
        public Staff[] staves;

        [Header("Behaviour")]
        public PlayerLogic logic = new PlayerLogic();

        static PlayerCharacter instance;

        InputReader input;

        public static PlayerCharacter Instance => instance;

        public bool HasComeBack { get; private set; }

        public PlayerLogic Logic => logic;

        public Collider2D Hitbox { get; private set; }

        public Collider2D Hurtbox { get; private set; }

        public BookString Books { get; private set; }

        void Reset()
        {
            var rigidbody2d = GetComponent<Rigidbody2D>();
            rigidbody2d.freezeRotation = true;
            rigidbody2d.gravityScale = gravityScale;
            rigidbody2d.interpolation = RigidbodyInterpolation2D.Interpolate;
            rigidbody2d.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rigidbody2d.sleepMode = RigidbodySleepMode2D.NeverSleep;

            var collider2d = GetComponent<Collider2D>();

            if (collider2d != null)
                logic.movement.FitGroundCheckTo(collider2d);
        }

        void OnValidate() => logic.Validate();

        void Awake()
        {
            if (!TryBecomeTheOnlyWizard())
                return;

            Hitbox = GetComponent<Collider2D>();
            Hurtbox = FindHurtbox();
            Books = GetComponentInChildren<BookString>();

            if (staves == null || staves.Length == 0)
                staves = GetComponentsInChildren<Staff>(true);

            input = new InputReader();

            logic.health.SetBaseHealth(startingHealth);
            StandOnTheCheckpoint();

            logic.Attach(GetComponent<Rigidbody2D>(), FindArt(), Hitbox, staves);
            logic.Died += OnDied;
        }

        void FixedUpdate() => logic.Simulate(Time.fixedDeltaTime);

        void Update() =>
            logic.Observe(input.Read(lookThreshold, lookHoldSeconds, Time.deltaTime), Time.deltaTime);

        void OnDestroy()
        {
            if (instance == this)
                instance = null;

            logic.Died -= OnDied;
        }

        bool TryBecomeTheOnlyWizard()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning($"A second wizard woke up in this scene. Destroying '{name}'.", this);
                Destroy(gameObject);
                return false;
            }

            instance = this;
            return true;
        }

        void StandOnTheCheckpoint()
        {
            if (!Checkpoints.TryTakeSpot(SceneManager.GetActiveScene().name, out Vector2 spot))
                return;

            transform.position = spot;
            GetComponent<Rigidbody2D>().position = spot;
            HasComeBack = true;
        }

        Collider2D FindHurtbox()
        {
            Transform child = transform.Find(HurtboxObjectName);
            Collider2D hurtbox = child != null ? child.GetComponent<Collider2D>() : null;

            if (hurtbox != null)
                return hurtbox;

            Debug.LogWarning($"'{name}' has no '{HurtboxObjectName}' child with a trigger " +
                             "collider, so its walking collider is used instead.", this);
            return Hitbox;
        }

        Transform FindArt()
        {
            Transform art = transform.Find(ArtObjectName);

            if (art == null)
                Debug.LogError($"'{name}' has no '{ArtObjectName}' child holding the wizard's art " +
                               "to turn and tumble.", this);

            return art;
        }

        void OnDied()
        {
            Checkpoints.RollBackTheRun();

            StartCoroutine(HopOffTheScreen());
            Invoke(nameof(ShowDeathMessage), secondsBeforeDeathMessage);
        }

        IEnumerator HopOffTheScreen()
        {
            var body = GetComponent<Rigidbody2D>();

            Hitbox.enabled = false;
            Hurtbox.enabled = false;
            body.linearVelocity = Vector2.zero;
            body.gravityScale = 0f;

            yield return new WaitForSeconds(deathPauseSeconds);

            body.gravityScale = gravityScale;
            body.linearVelocity = Vector2.up * deathHopSpeed;
        }

        void ShowDeathMessage()
        {
            ChoiceScreen screen = ChoiceScreen.Open(Loc.Get(Loc.Keys.DeathTitle),
                Loc.Get(Loc.Keys.DeathBlurb));

            if (screen == null)
                return;

            foreach (Checkpoints.Checkpoint place in Checkpoints.PlacesToComeBackTo())
                screen.Choice(NameOf(place), () => screen.CloseThen(() => ComeBackTo(place)));

            screen.Choice(Loc.Get(Loc.Keys.DeathStartAgain), () => screen.CloseThen(StartAgain));
            screen.Choice(Loc.Get(Loc.Keys.DeathMainMenu), () => screen.CloseThen(Game.LoadMainMenu));
        }

        static string NameOf(Checkpoints.Checkpoint place) =>
            place.IsWorldStart
                ? Loc.Format(Loc.Keys.DeathWorld, place.world)
                : Loc.Get(Loc.Keys.DeathLantern);

        static void ComeBackTo(Checkpoints.Checkpoint place) =>
            Game.LoadLevel(Checkpoints.GoBackTo(place));

        static void StartAgain()
        {
            Progress.ResetSave();
            Game.LoadFirstLevel();
        }

        void OnDrawGizmosSelected() => logic.DrawGizmos(transform.position);

        class InputReader
        {
            const string MoveAction = "Move";
            const string JumpAction = "Jump";
            const string WalkAction = "Walk";

            readonly InputAction moveAction = Controls.Player(MoveAction);
            readonly InputAction jumpAction = Controls.Player(JumpAction);
            readonly InputAction walkAction = Controls.Player(WalkAction);

            float secondsHeldDown;
            bool isWalking;

            public PlayerLogic.Intent Read(float lookThreshold, float holdSeconds, float deltaTime)
            {
                if (Game.IsPaused)
                {
                    secondsHeldDown = 0f;
                    return default;
                }

                Vector2 stick = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;

                secondsHeldDown = stick.y < -lookThreshold ? secondsHeldDown + deltaTime : 0f;

                if (walkAction != null && walkAction.WasPressedThisFrame())
                    isWalking = !isWalking;

                return new PlayerLogic.Intent
                {
                    Move = stick,
                    WasJumpPressed = jumpAction != null && jumpAction.WasPressedThisFrame(),
                    IsWalking = isWalking,
                    IsLookingDown = secondsHeldDown >= holdSeconds && secondsHeldDown > 0f,
                };
            }
        }
    }
}
