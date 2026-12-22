using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class WindZone2D : Zone
    {
        const float ArrowLengthPerBox = 0.25f;
        const float ArrowLengthOfZone = 0.4f;
        const float ArrowSpreadOfZone = 0.3f;
        const float ArrowHeadLength = 0.4f;
        const float ArrowHeadWidth = 0.25f;
        const int ArrowRows = 1;
        const float Half = 0.5f;

        const float StreaksPerSquareBox = 0.15f;
        const float StreakHeadroom = 2f;
        const float ShortestStreak = 0.1f;

        const float AirCheckStep = 0.5f;

        static readonly Color ZoneColour = new Color(0.55f, 0.85f, 1f, 0.35f);
        static readonly Color ArrowColour = new Color(0.55f, 0.85f, 1f, 0.9f);

        static readonly List<RaycastHit2D> Hits = new List<RaycastHit2D>();
        static readonly List<Collider2D> Overlaps = new List<Collider2D>();

        [Header("Wind")]
        [Tooltip("Speed the wind carries the wizard at, in boxes per second, turning with the " +
                 "object.")]
        [SerializeField] protected Vector2 push = new Vector2(-4f, 0f);

        [Tooltip("How quickly the wind takes hold once you step in, in boxes per second squared.")]
        [Min(0f)] [SerializeField] protected float rampup = 20f;

        [Tooltip("Fraction of the sideways push felt on the ground; up and down is always full.")]
        [Range(0f, 1f)] [SerializeField] protected float groundScale = 0.35f;

        [Header("Shelter")]
        [Tooltip("Ground with open air behind it shelters the wizard and stops the streaks; off " +
                 "blows through walls.")]
        [SerializeField] bool blockedByWalls = true;

        [Tooltip("Ground this close to the wind's source, in boxes, never shelters.")]
        [Min(0f)] [SerializeField] float sourceDepth = 1f;

        [Header("Streaks")]
        [Tooltip("Child particle system the zone aims along Push and spreads over its trigger; " +
                 "empty for none.")]
        [SerializeField] protected ParticleSystem streaks;

        [Tooltip("How far each streak flies, in boxes; keep it short.")]
        [Min(ShortestStreak)] [SerializeField] float streakTravel = 1.5f;

        protected Vector2 WorldPush => TurnWithThisObject(push);

        ContactFilter2D SolidGround => Layers.MakeSolidOnlyFilter(Layers.GroundMask);

        protected override void Reset()
        {
            base.Reset();
            affectsRagdolled = true;
        }

        protected virtual void Awake() => AimTheStreaks();

        protected override void OnPlayerEntered(PlayerCharacter wizard) { }

        protected override void OnPlayerInside(PlayerCharacter wizard, float fixedDeltaTime)
        {
            if (!CanBlowOn(wizard))
                return;

            wizard.Logic.Push(WorldPush, rampup, groundScale);
        }

        protected bool CanBlowOn(PlayerCharacter wizard) => CanAffect(wizard) && !IsSheltered(wizard);

        protected Vector2 TurnWithThisObject(Vector2 direction) =>
            transform.rotation * direction;

        protected virtual float CountStreaksPerSecond(float squareBoxes, float lifetime) =>
            squareBoxes * StreaksPerSquareBox;

        void AimTheStreaks()
        {
            var area = GetComponent<BoxCollider2D>();

            if (streaks == null || area == null || push.sqrMagnitude < Epsilon)
                return;

            Vector2 way = WorldPush;
            float lifetime = streakTravel / way.magnitude;

            PointTheStreaks(way, lifetime);
            FillTheZone(area, lifetime);
            StopTheStreaksAtWalls();
            streaks.Play();
        }

        void PointTheStreaks(Vector2 way, float lifetime)
        {
            ParticleSystem.MainModule main = streaks.main;
            main.startLifetime = lifetime;
            main.startRotation = -Mathf.Atan2(way.y, way.x);

            ParticleSystem.VelocityOverLifetimeModule velocity = streaks.velocityOverLifetime;
            velocity.x = way.x;
            velocity.y = way.y;
            velocity.z = 0f;
        }

        void FillTheZone(BoxCollider2D area, float lifetime)
        {
            ParticleSystem.ShapeModule shape = streaks.shape;
            shape.position = area.offset;
            shape.scale = new Vector3(area.size.x, area.size.y, 0f);

            Vector3 stretch = transform.lossyScale;
            float squareBoxes = Mathf.Abs(area.size.x * stretch.x * area.size.y * stretch.y);
            float perSecond = CountStreaksPerSecond(squareBoxes, lifetime);

            ParticleSystem.EmissionModule emission = streaks.emission;
            emission.rateOverTime = perSecond;

            ParticleSystem.MainModule main = streaks.main;
            main.maxParticles = Mathf.Max(main.maxParticles, Mathf.CeilToInt(perSecond * lifetime * StreakHeadroom));
        }

        void StopTheStreaksAtWalls()
        {
            ParticleSystem.CollisionModule collision = streaks.collision;
            collision.enabled = blockedByWalls;
            collision.type = ParticleSystemCollisionType.World;
            collision.mode = ParticleSystemCollisionMode.Collision2D;
            collision.collidesWith = Layers.GroundMask;
            collision.lifetimeLoss = 1f;
        }

        bool IsSheltered(PlayerCharacter wizard)
        {
            var area = GetComponent<BoxCollider2D>();

            if (!blockedByWalls || area == null || push.sqrMagnitude < Epsilon)
                return false;

            Vector2 from = wizard.Logic.movement.Position;
            Vector2 toSource = FindTheSourceEdge(area, from) - from;
            Vector2 upwind = toSource.normalized;
            float reach = toSource.magnitude - sourceDepth;

            if (reach <= 0f || Physics2D.Raycast(from, upwind, SolidGround, Hits, reach) == 0)
                return false;

            float wallDistance = FindNearestHitDistance();
            return HasAirBehindWall(from + upwind * wallDistance, upwind, reach - wallDistance);
        }

        static float FindNearestHitDistance()
        {
            float nearest = float.MaxValue;

            foreach (RaycastHit2D hit in Hits)
                nearest = Mathf.Min(nearest, hit.distance);

            return nearest;
        }

        bool HasAirBehindWall(Vector2 wallFace, Vector2 upwind, float depth)
        {
            for (float step = AirCheckStep; step < depth; step += AirCheckStep)
            {
                if (Physics2D.OverlapPoint(wallFace + upwind * step, SolidGround, Overlaps) == 0)
                    return true;
            }

            return false;
        }

        Vector2 FindTheSourceEdge(BoxCollider2D area, Vector2 worldPoint)
        {
            Vector2 local = transform.InverseTransformPoint(worldPoint);
            Vector2 upwind = transform.InverseTransformVector(-WorldPush);
            Vector2 half = area.size * Half;

            float distance = Mathf.Min(
                DistanceToSide(local.x, upwind.x, area.offset.x, half.x),
                DistanceToSide(local.y, upwind.y, area.offset.y, half.y));

            return transform.TransformPoint(local + upwind * Mathf.Max(0f, distance));
        }

        static float DistanceToSide(float point, float direction, float centre, float half)
        {
            if (Mathf.Abs(direction) < Epsilon)
                return float.MaxValue;

            float side = direction > 0f ? centre + half : centre - half;
            return (side - point) / direction;
        }

        void OnDrawGizmos() => DrawArrows(UnselectedGizmo);

        void OnDrawGizmosSelected() => DrawArrows(SelectedGizmo);

        void DrawArrows(float strength)
        {
            var shape = GetComponent<BoxCollider2D>();

            if (shape == null || push.sqrMagnitude < Epsilon)
                return;

            Bounds zone = shape.bounds;

            Gizmos.color = MakeFaded(ZoneColour, strength);
            Gizmos.DrawWireCube(zone.center, zone.size);

            DrawArrowRows(zone, strength);
        }

        void DrawArrowRows(Bounds zone, float strength)
        {
            Vector2 way = WorldPush.normalized;
            Vector2 across = new Vector2(-way.y, way.x);

            float narrow = Mathf.Min(zone.size.x, zone.size.y);

            float length = Mathf.Min(push.magnitude * ArrowLengthPerBox,
                                     narrow * ArrowLengthOfZone);
            float spread = narrow * ArrowSpreadOfZone;

            Gizmos.color = MakeFaded(ArrowColour, strength);

            for (int row = -ArrowRows; row <= ArrowRows; row++)
            {
                Vector2 middle = (Vector2)zone.center + across * (spread * row);
                DrawArrow(middle, way, across, length);
            }
        }

        static void DrawArrow(Vector2 middle, Vector2 way, Vector2 across, float length)
        {
            Vector2 tip = middle + way * length;

            Gizmos.DrawLine(middle - way * length, tip);
            Vector2 barb = tip - way * (length * ArrowHeadLength);
            Vector2 flare = across * (length * ArrowHeadWidth);

            Gizmos.DrawLine(tip, barb + flare);
            Gizmos.DrawLine(tip, barb - flare);
        }
    }
}
