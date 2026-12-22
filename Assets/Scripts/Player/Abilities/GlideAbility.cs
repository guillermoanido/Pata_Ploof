using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Glide", fileName = "Glide")]
    public class GlideAbility : Ability
    {
        const string CanopyName = "Glide Canopy";

        const float SlowestFallSpeed = 0.2f;

        const float LeastAirControl = 0.5f;

        [Header("Glide")]
        [Tooltip("Top sideways speed in the air with the canopy out, as a multiple of a run.")]
        [Min(1f)] [SerializeField] float airSpeed = 1.9f;

        [Tooltip("How hard the stick steers in the air with the canopy out, as a multiple of normal.")]
        [Min(LeastAirControl)] [SerializeField] float airControl = 1.6f;

        [Tooltip("How fast the wizard slows in the air with no stick held, as a fraction of normal.")]
        [Range(0.1f, 1f)] [SerializeField] float drag = 0.45f;

        [Tooltip("Touching down folds the canopy and starts the cooldown.")]
        [SerializeField] bool foldsOnLanding = true;

        [Header("Per Rank")]
        [Tooltip("One block per rank: element 0 is the spell as learned, then one per upgrade.")]
        [SerializeField] Tier[] tiers = { new Tier() };

        public override bool CanCast(PlayerLogic wizard) => wizard.State == PlayerState.Normal;

        public override string WhyNot(PlayerLogic wizard) =>
            wizard.State == PlayerState.Normal ? null : $"you are {wizard.State}";

        public override bool OnCast(PlayerLogic wizard)
        {
            wizard.spellbook.StateOf<Wing>(this).hasFlown = false;
            ShowCanopy(wizard, true);
            return true;
        }

        public override void ModifyStatsWhileLit(PlayerLogic wizard, PlayerLogic.Modifiers stats)
        {
            stats.FallSpeedMultiplier *= PickTier(tiers, wizard).FallSpeed;
            stats.AirSpeedMultiplier *= airSpeed;
            stats.AirControlMultiplier *= airControl;
            stats.AirDragMultiplier *= drag;
        }

        public override void OnLit(PlayerLogic wizard, float fixedDeltaTime)
        {
            Wing wing = wizard.spellbook.StateOf<Wing>(this);

            if (wizard.IsInWind)
                wizard.RestartFall();

            if (!wizard.movement.IsGrounded)
            {
                wing.hasFlown = true;
                return;
            }

            if (foldsOnLanding && wing.hasFlown)
                wizard.spellbook.Extinguish(this);
        }

        public override void OnEnded(PlayerLogic wizard) => ShowCanopy(wizard, false);

        public override void OnEquipped(PlayerLogic wizard) => ShowCanopy(wizard, false);

        protected override void Validate() => ValidateTiers(tiers);

        protected override void CleanUp(PlayerLogic wizard) => ShowCanopy(wizard, false);

        void ShowCanopy(PlayerLogic wizard, bool isShown) =>
            wizard.spellbook.StateOf<Wing>(this).canopy.Show(wizard, this, isShown);

        [System.Serializable]
        public class Tier
        {
            [Tooltip("Fall speed with the canopy out at this rank, as a fraction of normal, where 1 does not slow it.")]
            [Range(SlowestFallSpeed, 1f)] [SerializeField] float fallSpeed = 1f;

            public float FallSpeed => fallSpeed;
        }

        class Wing
        {
            public readonly WizardEffect canopy = new WizardEffect(CanopyName);
            public bool hasFlown;
        }
    }
}
