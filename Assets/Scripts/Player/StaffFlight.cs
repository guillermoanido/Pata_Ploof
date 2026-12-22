using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.Player
{
    [Serializable]
    public class StaffFloating
    {
        const float ShortestLeash = 0.5f;

        [Header("Flight")]
        [Tooltip("How far from the wizard the staff can float, in boxes, measured to its middle.")]
        [Min(ShortestLeash)] [SerializeField] float leash = 2f;

        [Tooltip("How fast it floats at full tilt, in boxes per second.")]
        [Min(0.1f)] [SerializeField] float speed = 5f;

        [Tooltip("How quickly it speeds up and stops, in boxes per second squared; lower is floatier but harder to stop at a ledge.")]
        [Min(1f)] [SerializeField] float acceleration = 30f;

        [Tooltip("How far ahead the staff drifts when the button is first held on the ground, in boxes; 0 keeps it in hand.")]
        [Min(0f)] [SerializeField] float sendForward = 1f;

        [Header("Finding a Place")]
        [Tooltip("How far to either side of the staff it can catch a ledge, in boxes.")]
        [Min(0.1f)] [SerializeField] float catchDistance = 0.85f;

        [Tooltip("Seconds a ledge must stay in reach before the staff plants there; 0 takes the first one.")]
        [Min(0f)] [SerializeField] float settleSeconds = 0.15f;

        [Tooltip("Seconds the staff takes to swing into the place it found.")]
        [Min(0f)] [SerializeField] float placeSeconds = 0.18f;

        [Header("Planted and Waiting")]
        [Tooltip("Widest gap at which the wizard gets on or grabs a planted staff, in boxes.")]
        [Min(0f)] [SerializeField] float mountReach = 0.5f;

        [Tooltip("A planted staff flies back once the wizard is further than this from it, in boxes, never less than Leash.")]
        [Min(1f)] [SerializeField] float waitDistance = 4f;

        [Tooltip("Seconds the staff takes to fly back to the wizard's hand.")]
        [Min(0f)] [SerializeField] float returnSeconds = 0.2f;

        [Header("Hover")]
        [Tooltip("How far the staff's art bobs up and down while it floats, in boxes, only for the look.")]
        [Min(0f)] [SerializeField] float bobHeight = 0.06f;

        [Tooltip("Bobs per second while it floats.")]
        [Min(0f)] [SerializeField] float bobSpeed = 1f;

        public float Leash => leash;

        public float Speed => speed;

        public float Acceleration => acceleration;

        public float SendForward => sendForward;

        public float CatchDistance => catchDistance;

        public float SettleSeconds => settleSeconds;

        public float PlaceSeconds => placeSeconds;

        public float MountReach => mountReach;

        public float WaitDistance => waitDistance;

        public float ReturnSeconds => returnSeconds;

        public float BobHeight => bobHeight;

        public float BobSpeed => bobSpeed;

        public void Validate() => waitDistance = Mathf.Max(leash, waitDistance);
    }


    public struct PlantingSpot
    {
        const float SameSpot = 0.2f;

        public Vector2 Lip;
        public int WallSide;

        public bool IsThroughPlanks => WallSide == 0;

        public bool IsSameAs(PlantingSpot other) =>
            WallSide == other.WallSide && Vector2.Distance(Lip, other.Lip) <= SameSpot;
    }

    public class StaffFlight
    {
        const float Half = 0.5f;
        const float BothSides = 2f;

        const float Skin = 0.02f;

        const float CoreHeight = 0.9f;

        const float SteerDeadzone = 0.2f;

        const float SentArrival = 0.05f;
        const float SentBraking = 0.5f;

        const int FacingLeft = -1;
        const int FacingRight = 1;

        static readonly List<Collider2D> Overlaps = new List<Collider2D>();
        static readonly List<RaycastHit2D> Rays = new List<RaycastHit2D>();

        readonly StaffFloating rules;
        readonly Rigidbody2D wielder;
        readonly Collider2D wielderHitbox;
        readonly ContactFilter2D solid;
        readonly Vector2 fullSize;
        readonly float baseHeight;

        Vector2 positionBefore;
        Vector2 wielderBefore;
        Vector2 velocity;

        Vector2 sentTo;
        bool isBeingSent;

        PlantingSpot spotInReach;
        float secondsInReach;

        public Vector2 Position { get; private set; }

        public int Facing { get; private set; }

        public bool IsInSight => CanSee(Position);

        public Vector2 DrawnPosition
        {
            get
            {
                float sinceStep = (Time.time - Time.fixedTime) / Time.fixedDeltaTime;
                return Vector2.Lerp(positionBefore, Position, sinceStep);
            }
        }

        Vector2 Eye => wielderHitbox.bounds.center;

        public StaffFlight(StaffFloating floating, Rigidbody2D body, Collider2D bodyHitbox,
            ContactFilter2D solidGround, Vector2 poleCentre, Vector2 poleSize)
        {
            rules = floating;
            wielder = body;
            wielderHitbox = bodyHitbox;
            solid = solidGround;
            fullSize = poleSize;
            baseHeight = poleCentre.y - poleSize.y * Half;
        }

        public void Begin(Vector2 from, int facing)
        {
            Position = from;
            positionBefore = from;
            wielderBefore = wielder.position;
            velocity = Vector2.zero;
            Facing = facing;
            sentTo = from + Vector2.right * (facing * rules.SendForward);
            isBeingSent = rules.SendForward > 0f;
        }

        public void Fly(Vector2 steer, float fixedDeltaTime)
        {
            positionBefore = Position;

            Vector2 wielderShift = FollowTheWielder();
            Accelerate(SteerOrKeepGoing(steer), fixedDeltaTime);

            if (!IsFree(MakeShape(CoreHeight)))
            {
                PullFreeOfTheWall(fixedDeltaTime);
                return;
            }

            Vector2 wanted = KeepOnTheLeash(Position + wielderShift + velocity * fixedDeltaTime);
            SlideBy(wanted - Position, fixedDeltaTime);
        }

        public bool HasSettledOn(PlantingSpot spot, float fixedDeltaTime)
        {
            if (!spot.IsSameAs(spotInReach))
                secondsInReach = 0f;

            spotInReach = spot;
            secondsInReach += fixedDeltaTime;

            return secondsInReach >= rules.SettleSeconds;
        }

        public void ForgetSpot() => secondsInReach = 0f;

        Vector2 FollowTheWielder()
        {
            Vector2 shift = wielder.position - wielderBefore;
            wielderBefore = wielder.position;
            sentTo += shift;
            return shift;
        }

        Vector2 SteerOrKeepGoing(Vector2 steer)
        {
            if (steer.magnitude > SteerDeadzone)
                isBeingSent = false;

            return isBeingSent ? SteerToWhereItWasSent() : steer;
        }

        Vector2 SteerToWhereItWasSent()
        {
            Vector2 toSpot = sentTo - Position;

            if (toSpot.magnitude <= SentArrival)
            {
                isBeingSent = false;
                return Vector2.zero;
            }

            return Vector2.ClampMagnitude(toSpot / SentBraking, 1f);
        }

        void Accelerate(Vector2 steer, float fixedDeltaTime)
        {
            TurnTowards(steer.x);
            velocity = Vector2.MoveTowards(velocity, Vector2.ClampMagnitude(steer, 1f) * rules.Speed,
                rules.Acceleration * fixedDeltaTime);
        }

        void TurnTowards(float steer)
        {
            if (Mathf.Abs(steer) > SteerDeadzone)
                Facing = steer < 0f ? FacingLeft : FacingRight;
        }

        Vector2 MakeShape(float height) =>
            new Vector2(fullSize.x, Mathf.Min(height, fullSize.y)) - Vector2.one * (Skin * BothSides);

        Vector2 CentreOf(Vector2 shape, Vector2 at) =>
            new Vector2(at.x, at.y + baseHeight + Skin + shape.y * Half);

        bool IsFree(Vector2 shape) =>
            Physics2D.OverlapBox(CentreOf(shape, Position), shape, 0f, solid, Overlaps) == 0;

        void PullFreeOfTheWall(float fixedDeltaTime)
        {
            velocity = Vector2.zero;
            Position = Vector2.MoveTowards(Position, wielder.position, rules.Speed * fixedDeltaTime);
        }

        Vector2 KeepOnTheLeash(Vector2 wanted)
        {
            var toMiddle = new Vector2(0f, baseHeight + fullSize.y * Half);
            Vector2 fromEye = wanted + toMiddle - Eye;

            return Eye + Vector2.ClampMagnitude(fromEye, rules.Leash) - toMiddle;
        }

        void SlideBy(Vector2 move, float fixedDeltaTime)
        {
            if (move.x != 0f && !CanSee(Position + new Vector2(move.x, 0f)))
                move.y = FindWayBackIntoSight(fixedDeltaTime);

            if (!TrySlide(new Vector2(0f, move.y)))
                velocity.y = 0f;

            if (!TrySlide(new Vector2(move.x, 0f)))
                velocity.x = 0f;
        }

        float FindWayBackIntoSight(float fixedDeltaTime)
        {
            float middle = Position.y + baseHeight + fullSize.y * Half;
            return Mathf.Clamp(Eye.y - middle, -rules.Speed * fixedDeltaTime,
                rules.Speed * fixedDeltaTime);
        }

        bool TrySlide(Vector2 move)
        {
            float distance = move.magnitude;

            if (distance <= 0f)
                return true;

            Vector2 way = move / distance;
            float clear = MeasureClearWay(way, distance);
            Vector2 next = Position + way * clear;

            if (!CanSee(next))
                return false;

            Position = next;
            return clear >= distance;
        }

        float MeasureClearWay(Vector2 way, float distance)
        {
            Vector2 whole = MakeShape(fullSize.y);
            Vector2 shape = IsFree(whole) ? whole : MakeShape(CoreHeight);

            if (Physics2D.BoxCast(CentreOf(shape, Position), shape, 0f, way, solid, Rays,
                    distance + Skin) == 0)
                return distance;

            return Mathf.Clamp(Rays[0].distance - Skin, 0f, distance);
        }

        bool CanSee(Vector2 at)
        {
            var foot = new Vector2(at.x, at.y + baseHeight + Skin);
            var top = new Vector2(foot.x, at.y + baseHeight + fullSize.y - Skin);

            return IsClearTo(top) || IsClearTo((foot + top) * Half) || IsClearTo(foot);
        }

        bool IsClearTo(Vector2 point) => Physics2D.Linecast(Eye, point, solid, Rays) == 0;
    }
}
