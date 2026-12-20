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
        [Tooltip("Gravity written onto the Rigidbody2D by Reset. 3 is the feel the rest of the " +
                 "tuning assumes - every fall, bounce and throw is worked out from it.")]
        [Min(PlayerLogic.Movement.MinGravityScale)] public float gravityScale = 3f;

        [Header("Stick Feel")]
        [Tooltip("Stick tilt needed before looking up or down counts. Raise it if a worn stick drifts.")]
        [Range(0f, 1f)] public float lookThreshold = 0.5f;

        [Tooltip("Seconds down has to be held before the camera drops to look ahead. Without it " +
                 "the camera lurches every time the stick brushes downward while walking, which " +
                 "reads as the camera being loose rather than as looking.")]
        [Min(0f)] public float lookHoldSeconds = 0.4f;

        [Header("Death")]
        [Tooltip("Seconds to wait once the wizard runs out of hearts, so the death can be seen, " +
                 "before the message saying so comes up. The message offers to start again, " +
                 "enter a checkpoint code or go back to the main menu. Dying wipes everything: " +
                 "Knowledge, spells, upgrades, the loadout, bonus hearts, finished levels and " +
                 "taken pickups. Settings and checkpoint codes are kept. After touching a " +
                 "Checkpoint the wizard comes back to it instead, this long after dying, with " +
                 "everything as it was at the touch.")]
        [Min(0f)] public float secondsBeforeDeathMessage = 2.5f;

        [Tooltip("Seconds the wizard hangs frozen in the air the moment they die, before the hop. " +
                 "The Death clip shows its first frame for this long, so change both together.")]
        [Min(0f)] public float deathPauseSeconds = 0.5f;

        [Tooltip("How fast the wizard hops up after the pause, in boxes per second. They then fall " +
                 "through everything and off the bottom of the screen, while the camera stays put.")]
        [Min(0f)] public float deathHopSpeed = 12f;

        [Header("Health")]
        [Tooltip("Hearts the wizard starts every run with. Heart Upgrades add to this, up to the " +
                 "Max Bonus Hearts under Logic > Health. The HUD draws one blip per heart.")]
        [Min(1)] public int startingHealth = 4;

        [Header("Staves")]
        [Tooltip("One staff per rank, weakest first. Only the staff for the current rank is left " +
                 "switched on - the others are switched off, and nothing else about any of them " +
                 "is touched. Leave it empty and the Staff objects under this one are used in " +
                 "hierarchy order.")]
        public Staff[] staves;

        [Header("Behaviour")]
        public PlayerLogic logic = new PlayerLogic();

        static PlayerCharacter instance;

        Controls controls;
        string checkpointLevel;

        public static PlayerCharacter Instance => instance;

        public bool HasComeBack { get; private set; }

        public PlayerLogic Logic => logic;

        public Collider2D Hitbox { get; private set; }

        public Collider2D Hurtbox { get; private set; }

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

            if (staves == null || staves.Length == 0)
                staves = GetComponentsInChildren<Staff>(true);

            controls = new Controls();

            logic.health.SetBaseHealth(startingHealth);
            StandOnTheCheckpoint();

            logic.Attach(GetComponent<Rigidbody2D>(), FindArt(), Hitbox, staves);
            logic.Died += OnDied;
        }

        void FixedUpdate() => logic.Simulate(Time.fixedDeltaTime);

        void Update() =>
            logic.Observe(controls.Read(lookThreshold, lookHoldSeconds, Time.deltaTime), Time.deltaTime);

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

            Debug.LogWarning($"'{name}' has no child called '{HurtboxObjectName}' with a trigger " +
                             "collider, so hazards and pickups only notice the collider the " +
                             "wizard walks with.", this);
            return Hitbox;
        }

        Transform FindArt()
        {
            Transform art = transform.Find(ArtObjectName);

            if (art == null)
                Debug.LogError($"'{name}' has no child called '{ArtObjectName}', so there is " +
                               "nothing to turn round when the wizard faces the other way or " +
                               "tumbles. Put the wizard's art under a child with that name.", this);

            return art;
        }

        void OnDied()
        {
            bool isComingBack = Checkpoints.TryGoBack(out checkpointLevel);

            if (!isComingBack)
                Progress.ResetSave();

            StartCoroutine(HopOffTheScreen());
            Invoke(isComingBack ? nameof(GoBackToTheCheckpoint) : nameof(ShowDeathMessage),
                secondsBeforeDeathMessage);
        }

        void GoBackToTheCheckpoint() => Game.LoadLevel(checkpointLevel);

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

            screen.Choice(Loc.Get(Loc.Keys.DeathStartAgain), () => screen.CloseThen(StartAgain));
            screen.Choice(Loc.Get(Loc.Keys.CodeEnter), () => screen.CloseThen(EnterCode));
            screen.Choice(Loc.Get(Loc.Keys.DeathMainMenu), () => screen.CloseThen(Game.LoadMainMenu));
        }

        static void StartAgain() => Game.LoadFirstLevel();

        void EnterCode() => CodeScreen.Open(ShowDeathMessage);

        void OnDrawGizmosSelected() => logic.DrawGizmos(transform.position);

        class Controls
        {
            readonly InputAction moveAction = Core.Controls.Player("Move");
            readonly InputAction jumpAction = Core.Controls.Player("Jump");
            readonly InputAction walkAction = Core.Controls.Player("Walk");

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
