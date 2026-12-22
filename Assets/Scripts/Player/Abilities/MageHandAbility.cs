using FallingWizard.World;
using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Mage Hand", fileName = "Mage Hand")]
    public class MageHandAbility : Ability
    {
        const float ShortestGrasp = 0.5f;

        public const float LongestGrasp = 6f;

        const float WidestSwing = 89f;

        const float StrongestPull = 6f;

        const float LeastSteer = 0.3f;

        const float LeastSpeed = 1f;

        const float LeastAhead = 0.25f;

        const float Half = 0.5f;

        [Header("Grasp")]
        [Tooltip("How far away a hand can catch the wizard, in boxes, unless the hand sets its " +
                 "own. Walls block it.")]
        [Range(ShortestGrasp, LongestGrasp)] public float graspRange = 3.25f;

        [Tooltip("How much nearer a hand straight ahead counts when two are in reach, in boxes. " +
                 "0 takes the nearest.")]
        [Range(0f, StrongestPull)] public float headingPull = 2f;

        [Tooltip("Pressing again while hanging lets go, or swings to a hand ahead. Off: only " +
                 "Jump lets go.")]
        public bool pressAgainToLetGo = true;

        [Header("Ranks")]
        [Tooltip("One block per rank. Element 0 is what learning it gives you.")]
        public Tier[] tiers = { new Tier() };

        public override bool CanCast(PlayerLogic wizard) =>
            (wizard.IsOnVine && pressAgainToLetGo) || FindHandToGrab(wizard) != null;

        public override string WhyNot(PlayerLogic wizard)
        {
            if (wizard.IsOnVine)
                return "no other hand is in reach ahead";

            if (!wizard.CanGrabVine)
                return $"you are {wizard.State} and cannot reach for anything";

            return WhyNoHandIsInReach(wizard);
        }

        public override bool OnCast(PlayerLogic wizard)
        {
            MagicHand next = FindHandToGrab(wizard);

            if (next != null)
                return wizard.TryGrabVine(DescribeHold(next, wizard));

            if (!wizard.IsOnVine || !pressAgainToLetGo)
                return false;

            wizard.LetGoOfVine();
            return true;
        }

        public MagicHand FindHandToShow(PlayerLogic wizard)
        {
            Tell tell = wizard.spellbook.StateOf<Tell>(this);

            if (tell.frame != Time.frameCount)
            {
                tell.frame = Time.frameCount;
                tell.hand = IsReadyInASlot(wizard) ? FindHandToGrab(wizard) : null;
            }

            return tell.hand;
        }

        public bool CanTake(PlayerLogic wizard, MagicHand hand) =>
            !IsHeldOrResting(wizard, hand) &&
            wizard.vine.TryFindHang(DescribeHold(hand, wizard), wizard.movement.Position, out _);

        public PlayerLogic.Vine.Hold DescribeHold(MagicHand hand, int rank)
        {
            Tier tier = TierAt(tiers, rank);

            return new PlayerLogic.Vine.Hold
            {
                Anchor = hand.Knot,
                Length = hand.length,

                MaxSwingDegrees = Mathf.Min(hand.maxSwing, tier.maxSwing),
                ClimbSpeed = tier.climbSpeed,
                Reach = ReachOf(hand),
            };
        }

        protected override void Validate()
        {
            graspRange = Mathf.Clamp(graspRange, ShortestGrasp, LongestGrasp);
            headingPull = Mathf.Clamp(headingPull, 0f, StrongestPull);

            ValidateTiers(tiers);
        }

        protected override void CleanUp(PlayerLogic wizard) => wizard.LetGoOfVine();

        MagicHand FindHandToGrab(PlayerLogic wizard)
        {
            if (!wizard.CanGrabVine)
                return null;

            Vector2 heading = FindHeading(wizard);
            MagicHand best = null;
            float bestScore = float.MaxValue;

            foreach (MagicHand hand in MagicHand.All)
            {
                if (!TryScore(wizard, hand, heading, out float score) || score >= bestScore ||
                    !CanTake(wizard, hand))
                    continue;

                bestScore = score;
                best = hand;
            }

            return best;
        }

        bool TryScore(PlayerLogic wizard, MagicHand hand, Vector2 heading, out float score)
        {
            float ahead = Vector2.Dot(heading, FindWayTo(wizard, hand));
            float distance = DistanceTo(wizard, hand);
            score = distance - ahead * headingPull;

            if (wizard.IsOnVine && ahead < LeastAhead)
                return false;

            return distance <= ReachOf(hand);
        }

        float ReachOf(MagicHand hand) =>
            hand.graspRange > 0f ? Mathf.Max(ShortestGrasp, hand.graspRange) : graspRange;

        static Vector2 FindHeading(PlayerLogic wizard)
        {
            Vector2 stick = wizard.Steering.Move;

            if (stick.magnitude > LeastSteer)
                return stick.normalized;

            Vector2 velocity = wizard.IsOnVine
                ? wizard.vine.SwingVelocity
                : wizard.movement.Velocity;

            return velocity.magnitude > LeastSpeed ? velocity.normalized : Vector2.zero;
        }

        static Vector2 FindWayTo(PlayerLogic wizard, MagicHand hand)
        {
            Vector2 middle = hand.Knot + Vector2.down * (hand.length * Half);

            return (middle - wizard.movement.Position).normalized;
        }

        float DistanceTo(PlayerLogic wizard, MagicHand hand) =>
            wizard.vine.DistanceToSwing(DescribeHold(hand, wizard), wizard.movement.Position);

        PlayerLogic.Vine.Hold DescribeHold(MagicHand hand, PlayerLogic wizard) =>
            DescribeHold(hand, wizard.spellbook.RankOf(this));

        bool IsHeldOrResting(PlayerLogic wizard, MagicHand hand) =>
            hand.IsBeingRidden || IsResting(wizard, hand);

        bool IsResting(PlayerLogic wizard, MagicHand hand) =>
            wizard.vine.HasJustLeft(hand.Knot, PickTier(tiers, wizard).sameHandCooldown);

        bool IsReadyInASlot(PlayerLogic wizard)
        {
            if (wizard.IsStunned)
                return false;

            foreach (PlayerLogic.Spellbook.Slot slot in wizard.spellbook.Slots)
                if (slot.Ability == this)
                    return wizard.spellbook.IsReadyToCast(slot);

            return false;
        }

        string WhyNoHandIsInReach(PlayerLogic wizard)
        {
            if (MagicHand.All.Count == 0)
                return "there is not a single Magic Hand in this scene";

            bool isOneBlocked = false;

            foreach (MagicHand hand in MagicHand.All)
            {
                if (DistanceTo(wizard, hand) > ReachOf(hand))
                    continue;

                if (IsResting(wizard, hand))
                    return "you only just let go of that hand";

                isOneBlocked |= !CanTake(wizard, hand);
            }

            return isOneBlocked
                ? "something is between you and the hand"
                : "no Magic Hand is close enough";
        }

        [System.Serializable]
        public class Tier : ITier
        {
            [Tooltip("How far the hand swings either side of straight down, in degrees.")]
            [Range(0f, WidestSwing)] public float maxSwing = 30f;

            [Tooltip("Climbing up and down, in boxes per second. 0 means you cannot - that is " +
                     "rank 1, and unlocking it is the upgrade.")]
            [Min(0f)] public float climbSpeed = 0f;

            [Tooltip("Seconds before the same Magic Hand can be grabbed again. 0 allows it at " +
                     "once.")]
            [Min(0f)] public float sameHandCooldown = 2f;

            public void Validate()
            {
                maxSwing = Mathf.Clamp(maxSwing, 0f, WidestSwing);
                climbSpeed = Mathf.Max(0f, climbSpeed);
                sameHandCooldown = Mathf.Max(0f, sameHandCooldown);
            }
        }

        class Tell
        {
            public int frame;
            public MagicHand hand;
        }
    }
}
