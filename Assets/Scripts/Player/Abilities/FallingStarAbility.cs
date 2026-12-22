using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Falling Star", fileName = "Falling Star")]
    public class FallingStarAbility : Ability
    {
        const string TrailName = "Falling Star Trail";

        const float ShallowestDive = 10f;
        const float SteepestDive = 80f;
        const float SlowestDive = 1f;
        const float ShallowestDepth = 0.5f;

        [Header("Dive")]
        [Tooltip("How steeply the dive goes down, in degrees below level, where 45 travels as far sideways as down.")]
        [Range(ShallowestDive, SteepestDive)] [SerializeField] float diveAngle = 45f;

        [Tooltip("Speed along the dive, in boxes per second.")]
        [Min(SlowestDive)] [SerializeField] float diveSpeed = 12f;

        [Tooltip("How far down the dive reaches, in boxes, so the ground must be this close for it to save the fall.")]
        [Min(ShallowestDepth)] [SerializeField] float diveDepth = 1.25f;

        [Header("Bounce")]
        [Tooltip("How high a dive that reaches the ground bounces the wizard, in boxes; keep it at or under Safe Fall Distance.")]
        [Min(0f)] [SerializeField] float bounceHeight = 2f;

        [Tooltip("Sideways speed the bounce carries on with, the way the dive was going, in boxes per second.")]
        [Min(0f)] [SerializeField] float bounceOnward = 2f;

        public override bool CanCast(PlayerLogic wizard) =>
            wizard.State == PlayerState.Ragdoll && !wizard.IsDiving;

        public override string WhyNot(PlayerLogic wizard)
        {
            if (wizard.IsDiving)
                return "you are already diving";

            return wizard.State == PlayerState.Ragdoll
                ? null
                : "it only works while you are tumbling";
        }

        public override bool OnCast(PlayerLogic wizard)
        {
            int way = PickTheWay(wizard);
            var bounce = new PlayerLogic.Ragdoll.Bounce(bounceHeight, way * bounceOnward);

            if (!wizard.TryDive(FindDiveVelocity(way), diveDepth, bounce))
                return false;

            wizard.spellbook.StateOf<Trail>(this).effect.Play(wizard, this);
            return true;
        }

        public override void OnLit(PlayerLogic wizard, float fixedDeltaTime)
        {
            if (!wizard.IsDiving)
                wizard.spellbook.Extinguish(this);
        }

        public override void OnEnded(PlayerLogic wizard) => LetTheTrailFade(wizard);

        public override void OnEquipped(PlayerLogic wizard) => LetTheTrailFade(wizard);

        protected override void CleanUp(PlayerLogic wizard) => LetTheTrailFade(wizard);

        static int PickTheWay(PlayerLogic wizard)
        {
            PlayerLogic.Movement movement = wizard.movement;
            float steer = wizard.Steering.Move.x;

            if (Mathf.Abs(steer) > movement.SteerDeadzone)
                return PlayerLogic.Movement.GetDirectionOf(steer);

            return movement.HorizontalSpeed > movement.SteerDeadzone
                ? PlayerLogic.Movement.GetDirectionOf(movement.Velocity.x)
                : movement.Facing;
        }

        Vector2 FindDiveVelocity(int way)
        {
            float radians = diveAngle * Mathf.Deg2Rad;

            return new Vector2(way * Mathf.Cos(radians), -Mathf.Sin(radians)) * diveSpeed;
        }

        void LetTheTrailFade(PlayerLogic wizard) =>
            wizard.spellbook.StateOf<Trail>(this).effect.LetFade(wizard, this);

        class Trail
        {
            public readonly WizardEffect effect = new WizardEffect(TrailName);
        }
    }
}
