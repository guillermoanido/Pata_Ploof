using FallingWizard.World;
using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Mage Hand", fileName = "Mage Hand")]
    public class MageHandAbility : Ability
    {
        const float WidestSwing = 89f;

        [Header("Grasp")]
        [Tooltip("Pressing again while hanging lets go. Off means only Jump lets go, which frees " +
                 "the button up but makes a mistimed grab harder to undo.")]
        public bool pressAgainToLetGo = true;

        [Header("Ranks")]
        [Tooltip("One block per rank. Element 0 is what learning it gives you.")]
        public Tier[] tiers = { new Tier() };

        public override void ModifyStats(PlayerLogic wizard, PlayerLogic.Modifiers stats)
        {
            if (!wizard.spellbook.IsReadyToCast(this))
                return;

            MagicHand vine = FindHandToGrab(wizard);

            if (vine != null)
                vine.GlowThisStep();
        }

        public override bool CanCast(PlayerLogic wizard) =>
            wizard.IsOnVine ? pressAgainToLetGo : FindHandToGrab(wizard) != null;

        public override string WhyNot(PlayerLogic wizard)
        {
            if (wizard.IsOnVine)
                return "'press again to let go' is switched off on this spell";

            if (wizard.State != PlayerState.Normal)
                return $"you are {wizard.State} and cannot reach for anything";

            if (!wizard.CanGrabVine)
                return "you only just let go of one";

            return WhyNoVineIsInReach(wizard);
        }

        public override bool OnCast(PlayerLogic wizard)
        {
            if (wizard.IsOnVine)
            {
                LetGo(wizard);
                return true;
            }

            MagicHand vine = FindHandToGrab(wizard);

            if (vine == null || !wizard.TryGrabVine(DescribeHold(wizard, vine)))
                return false;

            vine.CallDown();

            wizard.spellbook.StateOf<Grip>(this).held = vine;
            return true;
        }

        protected override void Validate() => ValidateTiers(tiers);

        protected override void CleanUp(PlayerLogic wizard) => LetGo(wizard);

        MagicHand FindHandToGrab(PlayerLogic wizard)
        {
            if (!wizard.CanGrabVine)
                return null;

            MagicHand resting = FindRestingHand(wizard);
            MagicHand closest = null;
            float closestGap = float.MaxValue;

            foreach (MagicHand vine in MagicHand.All)
            {
                float gap = vine.DistanceTo(wizard.movement.Position);

                if (vine == resting || gap > vine.grabRange || gap >= closestGap)
                    continue;

                if (!wizard.CanHoldVine(DescribeHold(wizard, vine)))
                    continue;

                closestGap = gap;
                closest = vine;
            }

            return closest;
        }

        MagicHand FindRestingHand(PlayerLogic wizard)
        {
            Grip grip = wizard.spellbook.StateOf<Grip>(this);

            return Time.time < grip.freeAgainAt ? grip.letGoOf : null;
        }

        PlayerLogic.Vine.Hold DescribeHold(PlayerLogic wizard, MagicHand vine)
        {
            Tier tier = PickTier(tiers, wizard);

            return new PlayerLogic.Vine.Hold
            {
                Anchor = vine.Knot,
                Length = vine.length,

                MaxSwingDegrees = Mathf.Min(vine.maxSwing, tier.maxSwing),
                ClimbSpeed = tier.climbSpeed,
                SnapLimit = vine.grabRange,
            };
        }

        string WhyNoVineIsInReach(PlayerLogic wizard)
        {
            if (MagicHand.All.Count == 0)
                return "there is not a single Magic Hand in this scene";

            MagicHand vine = MagicHand.Nearest(wizard.movement.Position, FindRestingHand(wizard));

            if (vine == null)
                return "no Magic Hand is close enough that you did not just let go of - look " +
                       "for one that has started glowing";

            float snap = wizard.GrabSnapDistance(DescribeHold(wizard, vine));

            if (snap > vine.grabRange)
                return $"the hand would have to drag you {snap:0.0} boxes to reach it, further " +
                       $"than its Grab Range of {vine.grabRange:0.0} - get level with the rope " +
                       "rather than standing over where it is tied";

            return "the ground is in the way: the rope cannot hang through anything solid, and " +
                   "the hand cannot pull you through it either";
        }

        void LetGo(PlayerLogic wizard)
        {
            Grip grip = wizard.spellbook.StateOf<Grip>(this);

            if (grip.held != null)
            {
                grip.held.RollUp();
                grip.letGoOf = grip.held;
                grip.freeAgainAt = Time.time + PickTier(tiers, wizard).sameHandCooldown;
                grip.held = null;
            }

            if (wizard.IsOnVine)
                wizard.LetGoOfVine();
        }

        [System.Serializable]
        public class Tier : ITier
        {
            [Tooltip("How far the hand leans either side of straight down, in degrees. The vine " +
                     "and the wizard both keep their own ceiling; the smallest of the three wins.")]
            [Range(0f, WidestSwing)] public float maxSwing = 30f;

            [Tooltip("Climbing up and down, in boxes per second. 0 means you cannot - that is " +
                     "rank 1, and unlocking it is the upgrade.")]
            [Min(0f)] public float climbSpeed = 0f;

            [Tooltip("Seconds after letting go of a Magic Hand before the spell can grab that same " +
                     "hand again. Any other Magic Hand in reach can be grabbed at once. 0 lets " +
                     "you catch the same one straight back, which is the last rank's reward.")]
            [Min(0f)] public float sameHandCooldown = 2f;

            public void Validate()
            {
                maxSwing = Mathf.Clamp(maxSwing, 0f, WidestSwing);
                climbSpeed = Mathf.Max(0f, climbSpeed);
                sameHandCooldown = Mathf.Max(0f, sameHandCooldown);
            }
        }

        class Grip
        {
            public MagicHand held;
            public MagicHand letGoOf;
            public float freeAgainAt;
        }
    }
}
