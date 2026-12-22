using UnityEngine;

namespace FallingWizard.Player
{
    [DefaultExecutionOrder(RunAfterTheWizard)]
    public class PlayerAnimator : MonoBehaviour
    {
        const int RunAfterTheWizard = 50;

        public const int ModeGround = 0;
        public const int ModeStaff = 1;
        public const int ModeRagdoll = 2;
        public const int ModeDead = 3;

        static readonly int ModeId = Animator.StringToHash("Mode");
        static readonly int GroundedId = Animator.StringToHash("Grounded");
        static readonly int MovingId = Animator.StringToHash("Moving");
        static readonly int WalkingId = Animator.StringToHash("Walking");
        static readonly int SpeedId = Animator.StringToHash("Speed");
        static readonly int ClimbRateId = Animator.StringToHash("ClimbRate");
        static readonly int ClimbUpId = Animator.StringToHash("ClimbUp");
        static readonly int ClimbDownId = Animator.StringToHash("ClimbDown");
        static readonly int RagdollVariantId = Animator.StringToHash("RagdollVariant");
        static readonly int HurtId = Animator.StringToHash("Hurt");
        static readonly int StunnedId = Animator.StringToHash("Stunned");

        [Header("Ragdoll")]
        [Tooltip("How many tumble poses to cycle; each needs a Ragdoll state in " +
                 "Player.controller.")]
        [Min(1)] public int ragdollVariants = 3;

        [Header("Locomotion")]
        [Tooltip("Speed below which the wizard counts as standing still, in boxes per second.")]
        [Min(0f)] public float standStillSpeed = 0.1f;

        [Tooltip("Min and max cycle-rate multiplier for Walk and Run.")]
        public Vector2 cycleRateRange = new Vector2(0.5f, 1.5f);

        [Header("Effects")]
        [Tooltip("Particles played when a hazard trips the wizard into a tumble. Empty for none.")]
        public ParticleSystem impactStars;

        [Header("Looks")]
        [Tooltip("Child switched on while Walk is on. Empty for none.")]
        public GameObject walkingLook;

        PlayerCharacter character;
        Animator animator;

        int lastHealth;
        int chosenRagdollVariant;
        bool wasOnStaff;
        bool wasRagdolling;
        bool wasDownOnTheFloor;

        void Awake()
        {
            character = GetComponent<PlayerCharacter>();

            if (character == null)
            {
                Debug.LogError($"'{name}' needs a PlayerCharacter on the same object.", this);
                enabled = false;
                return;
            }

            animator = GetComponentInChildren<Animator>();
        }

        void Start()
        {
            lastHealth = character.Logic.health.Current;
            character.Logic.Impacted += PlayImpactStars;
        }

        void Update()
        {
            PlayerLogic wizard = character.Logic;

            ShowWalkingLook(wizard);

            if (animator == null)
                return;

            int mode = ChooseMode(wizard);

            WatchForAHit(wizard, mode);
            SetAnimatorParameters(wizard, mode);
            WatchForAClimbStarting(wizard, mode);
            WatchForATumble(mode, wizard.movement);
        }

        void OnDestroy()
        {
            if (character != null)
                character.Logic.Impacted -= PlayImpactStars;
        }

        void ShowWalkingLook(PlayerLogic wizard)
        {
            bool isShown = wizard.Steering.IsWalking && wizard.health.IsAlive;

            if (walkingLook != null && walkingLook.activeSelf != isShown)
                walkingLook.SetActive(isShown);
        }

        void WatchForAHit(PlayerLogic wizard, int mode)
        {
            PlayerLogic.Health health = wizard.health;
            bool wasHit = health.Current < lastHealth && health.IsInvulnerable && health.IsAlive;

            lastHealth = health.Current;

            if (wasHit && mode == ModeGround && !wizard.IsStunned)
                animator.SetTrigger(HurtId);
        }

        static int ChooseMode(PlayerLogic wizard)
        {
            if (!wizard.health.IsAlive)
                return ModeDead;

            if (wizard.State == PlayerState.Ragdoll || wizard.IsHeldStill)
                return ModeRagdoll;

            if (wizard.State == PlayerState.OnStaff)
                return ModeStaff;

            return ModeGround;
        }

        void SetAnimatorParameters(PlayerLogic wizard, int mode)
        {
            PlayerLogic.Movement movement = wizard.movement;

            bool isGrounded = wizard.State != PlayerState.OnVine && movement.IsGrounded;
            bool isMoving = mode == ModeGround && isGrounded && movement.HorizontalSpeed > standStillSpeed;

            bool isWalking = wizard.Steering.IsWalking;

            animator.SetInteger(ModeId, mode);
            animator.SetBool(GroundedId, isGrounded);
            animator.SetBool(MovingId, isMoving);
            animator.SetBool(WalkingId, isWalking);
            animator.SetBool(StunnedId, wizard.IsStunned);
            animator.SetFloat(SpeedId, CalculateCycleRate(wizard, movement, isWalking));
            animator.SetFloat(ClimbRateId, CalculateClimbRate(wizard, mode));
        }

        float CalculateCycleRate(PlayerLogic wizard, PlayerLogic.Movement movement, bool isWalking)
        {
            float topSpeed = (isWalking ? movement.walkSpeed : movement.runSpeed) *
                             wizard.Stats.MoveSpeedMultiplier;

            if (topSpeed <= Mathf.Epsilon)
                return 1f;

            return Mathf.Clamp(movement.HorizontalSpeed / topSpeed, cycleRateRange.x, cycleRateRange.y);
        }

        float CalculateClimbRate(PlayerLogic wizard, int mode)
        {
            if (mode != ModeStaff || !wizard.HasPole)
                return 0f;

            Staff.Pole pole = wizard.Pole;
            float lean = wizard.Steering.Lean;

            if (Mathf.Abs(lean) <= pole.leanThreshold)
                return 0f;

            if ((lean > 0f && pole.IsAtTop) || (lean < 0f && pole.IsAtBottom))
                return 0f;

            return Mathf.Sign(lean);
        }

        void WatchForAClimbStarting(PlayerLogic wizard, int mode)
        {
            bool isOnStaff = mode == ModeStaff;

            if (isOnStaff && !wasOnStaff)
                animator.SetTrigger(wizard.HasPole && wizard.Pole.IsClimbing
                    ? ClimbUpId
                    : ClimbDownId);

            wasOnStaff = isOnStaff;
        }

        void WatchForATumble(int mode, PlayerLogic.Movement movement)
        {
            bool isRagdolling = mode == ModeRagdoll;

            bool isDownOnTheFloor = isRagdolling && movement.IsGrounded;

            if ((isRagdolling && !wasRagdolling) || (isDownOnTheFloor && !wasDownOnTheFloor))
            {
                chosenRagdollVariant = ragdollVariants <= 1
                    ? 0
                    : (chosenRagdollVariant + 1) % ragdollVariants;

                animator.SetInteger(RagdollVariantId, chosenRagdollVariant);
            }

            wasRagdolling = isRagdolling;
            wasDownOnTheFloor = isDownOnTheFloor;
        }

        void PlayImpactStars()
        {
            if (impactStars != null)
                impactStars.Play();
        }
    }
}
