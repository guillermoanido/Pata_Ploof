using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.World;
using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Star Slap", fileName = "Star Slap")]
    public class StarSlapAbility : Ability
    {
        const float ShortestReach = 0.5f;
        const float AimStep = 45f;
        const float LeastAimPart = 0.1f;
        const float SweepSkin = 0.05f;
        const float BothSides = 2f;

        static readonly ContactFilter2D SolidGround = Layers.MakeSolidOnlyFilter(Layers.GroundMask);
        static readonly List<RaycastHit2D> Hits = new List<RaycastHit2D>();
        static readonly List<Furniture> InTheWay = new List<Furniture>();

        [Header("Shove")]
        [Tooltip("Sideways speed a slap sends the wizard off at, in boxes per second. Falling " +
                 "speed is unchanged.")]
        [Min(0f)] public float sidewaysShove = 9f;

        [Tooltip("Downward speed a slap against a ceiling gives, in boxes per second.")]
        [Min(0f)] public float downwardShove = 6f;

        [Tooltip("Seconds the stick cannot steer after a shove, so the slap carries the wizard " +
                 "instead of being steered straight back out of.")]
        [Min(0f)] public float steeringLockout = 0.2f;

        [Header("Furniture")]
        [Tooltip("Speed the hand knocks furniture at, in boxes per second for a Mass of 1.")]
        [Min(0f)] public float furnitureKnock = 6f;

        [Header("Hand")]
        [Tooltip("Hand shown where the slap lands, drawn pointing right. Empty shows nothing.")]
        public GameObject handPrefab;

        [Tooltip("Seconds the hand stays before it is removed.")]
        [Min(0f)] public float handSeconds = 0.35f;

        [Header("Ranks")]
        [Tooltip("One block per rank. Element 0 is what learning it gives you.")]
        public Tier[] tiers = { new Tier() };

        public override bool CanCast(PlayerLogic wizard) => IsFreeToSlap(wizard);

        public override string WhyNot(PlayerLogic wizard)
        {
            if (IsFreeToSlap(wizard))
                return null;

            return wizard.IsDiving ? "you are diving" : $"you are {wizard.State} and your hands are busy";
        }

        public override bool OnCast(PlayerLogic wizard)
        {
            wizard.SlowTumble(PickTier(tiers, wizard).tumbleSlowdown);

            Swing swing = Aim(wizard);

            foreach (Furniture piece in InTheWay)
                piece.TakeSlap(swing.direction * furnitureKnock);

            if (swing.shove != Vector2.zero)
                wizard.Shove(swing.shove, steeringLockout);

            ShowHand(swing);
            return true;
        }

        protected override void Validate() => ValidateTiers(tiers);

        static bool IsFreeToSlap(PlayerLogic wizard) =>
            (wizard.State == PlayerState.Normal || wizard.State == PlayerState.Ragdoll) &&
            !wizard.IsDiving;

        Swing Aim(PlayerLogic wizard)
        {
            var swing = new Swing { direction = PickDirection(wizard) };
            Bounds body = wizard.movement.HitboxBounds;
            float reach = PickTier(tiers, wizard).reach;

            swing.handPoint = FindFullReach(body, swing.direction, reach);

            if (TryFindSurface(body, swing.direction, reach, out RaycastHit2D surface))
            {
                reach = surface.distance;
                swing.handPoint = surface.point;
                swing.shove = FindShove(wizard.movement.Velocity, swing.direction);
            }

            if (TryFindFurniture(body, swing.direction, reach, out Vector2 nearestPiece) &&
                surface.collider == null)
                swing.handPoint = nearestPiece;

            return swing;
        }

        static Vector2 PickDirection(PlayerLogic wizard)
        {
            Vector2 stick = wizard.Steering.Move;

            if (stick.magnitude <= wizard.movement.steerDeadzone)
                return new Vector2(wizard.movement.Facing, 0f);

            float degrees = Mathf.Round(Mathf.Atan2(stick.y, stick.x) * Mathf.Rad2Deg / AimStep) * AimStep;
            float radians = degrees * Mathf.Deg2Rad;

            return new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
        }

        static Vector2 FindFullReach(Bounds body, Vector2 direction, float reach)
        {
            float edge = Mathf.Abs(direction.x) * body.extents.x + Mathf.Abs(direction.y) * body.extents.y;
            return (Vector2)body.center + direction * (edge + reach);
        }

        static bool TryFindSurface(Bounds body, Vector2 direction, float reach,
            out RaycastHit2D nearest)
        {
            nearest = default;
            Physics2D.BoxCast(body.center, ShrinkForSweep(body.size), 0f, direction, SolidGround, Hits, reach);

            foreach (RaycastHit2D hit in Hits)
                if (nearest.collider == null || hit.distance < nearest.distance)
                    nearest = hit;

            return nearest.collider != null;
        }

        static Vector2 ShrinkForSweep(Vector2 size) =>
            new Vector2(Mathf.Max(0f, size.x - SweepSkin * BothSides),
                Mathf.Max(0f, size.y - SweepSkin * BothSides));

        Vector2 FindShove(Vector2 velocity, Vector2 direction)
        {
            Vector2 shove = Vector2.zero;

            if (Mathf.Abs(direction.x) > LeastAimPart)
            {
                int away = -PlayerLogic.Movement.GetDirectionOf(direction.x);
                shove.x = away * Mathf.Max(0f, sidewaysShove - away * velocity.x);
            }

            if (direction.y > LeastAimPart)
                shove.y = Mathf.Min(0f, -downwardShove - velocity.y);

            return shove;
        }

        static bool TryFindFurniture(Bounds body, Vector2 direction, float reach,
            out Vector2 nearestPoint)
        {
            InTheWay.Clear();
            nearestPoint = body.center;
            float nearest = float.MaxValue;

            Physics2D.BoxCast(body.center, ShrinkForSweep(body.size), 0f, direction,
                ContactFilter2D.noFilter, Hits, reach);

            foreach (RaycastHit2D hit in Hits)
            {
                Furniture piece = hit.rigidbody != null ? hit.rigidbody.GetComponent<Furniture>() : null;

                if (piece == null || InTheWay.Contains(piece))
                    continue;

                InTheWay.Add(piece);

                if (hit.distance < nearest)
                {
                    nearest = hit.distance;
                    nearestPoint = hit.point;
                }
            }

            return InTheWay.Count > 0;
        }

        void ShowHand(Swing swing)
        {
            if (handPrefab == null)
                return;

            bool isMirrored = swing.direction.x < -LeastAimPart;
            GameObject hand = Instantiate(handPrefab, swing.handPoint, TurnToward(swing.direction, isMirrored));
            hand.name = handPrefab.name;

            if (isMirrored)
            {
                Vector3 scale = hand.transform.localScale;
                hand.transform.localScale = new Vector3(-scale.x, scale.y, scale.z);
            }

            Destroy(hand, handSeconds);
        }

        static Quaternion TurnToward(Vector2 direction, bool isMirrored)
        {
            Vector2 drawn = isMirrored ? -direction : direction;
            return Quaternion.Euler(0f, 0f, Mathf.Atan2(drawn.y, drawn.x) * Mathf.Rad2Deg);
        }

        [System.Serializable]
        public class Tier : ITier
        {
            [Tooltip("How far the hand reaches at this rank, in boxes from the wizard's edge.")]
            [Min(ShortestReach)] public float reach = 2f;

            [Tooltip("Fraction of a tumbling wizard's speed each slap removes at this rank. 0 " +
                     "removes none.")]
            [Range(0f, 1f)] public float tumbleSlowdown = 0f;

            public void Validate()
            {
                reach = Mathf.Max(ShortestReach, reach);
                tumbleSlowdown = Mathf.Clamp01(tumbleSlowdown);
            }
        }

        struct Swing
        {
            public Vector2 direction;
            public Vector2 handPoint;
            public Vector2 shove;
        }
    }
}
