using System;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Rigidbody2D))]
    [DefaultExecutionOrder(RunBeforeTheWizard)]
    public class MovingPlatform : MonoBehaviour, ISleepable
    {
        const int RunBeforeTheWizard = -50;

        const float ShortestPath = 0.01f;

        static readonly Color PathColour = new Color(0.86f, 0.62f, 0.3f);

        [Header("Path")]
        [Tooltip("The far end of the path, in boxes from where it is placed. Keep the path and a " +
                 "box above it clear.")]
        public Vector2 travel = new Vector2(4f, 0f);

        [Tooltip("Speed along the path, in boxes per second. 0 holds it still.")]
        [Min(0f)] public float speed = 2f;

        [Tooltip("Seconds it waits at each end.")]
        [Min(0f)] public float pauseSeconds = 0.5f;

        [Tooltip("Where on the path it starts, from 0 (placed spot) to 1 (far end).")]
        [Range(0f, 1f)] public float startAlong = 0f;

        [Tooltip("Seconds it waits before its first move. 0 sets off at once.")]
        [Min(0f)] public float startDelaySeconds = 0f;

        [Header("Telekinesis")]
        [Tooltip("Telekinesis can hold this platform still. Untick for one that must always " +
                 "move.")]
        public bool canSleep = true;

        [Tooltip("Child shown while Telekinesis holds the platform. Empty looks the same asleep.")]
        public GameObject asleepLook;

        [NonSerialized] Rigidbody2D body;
        [NonSerialized] Vector2 start;
        [NonSerialized] float along;
        [NonSerialized] bool isHeadingOut = true;
        [NonSerialized] float pauseLeft;
        [NonSerialized] float asleepUntil;

        public bool IsAsleep => Time.time < asleepUntil;

        public bool CanSleepNow => canSleep && !IsAsleep;

        float PathLength => Mathf.Max(ShortestPath, travel.magnitude);

        bool IsInPlay => Application.isPlaying && body != null;

        Vector2 PathStart => IsInPlay ? start : (Vector2)transform.position;

        Vector2 CurrentPosition => IsInPlay ? body.position : (Vector2)transform.position;

        void Reset()
        {
            var platformBody = GetComponent<Rigidbody2D>();
            platformBody.bodyType = RigidbodyType2D.Kinematic;
            platformBody.interpolation = RigidbodyInterpolation2D.Interpolate;

            gameObject.layer = Layers.Ground;
        }

        void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            start = body.position;

            along = startAlong;
            isHeadingOut = along < 1f;
            pauseLeft = startDelaySeconds;

            PlaceAt(PointAlong(along));
            ShowLook(asleepLook, false);
            WarnIfNotOnGround();
        }

        void FixedUpdate()
        {
            if (IsAsleep)
                return;

            MoveAlongThePath();

            Vector2 next = PointAlong(along);
            Vector2 velocity = (next - body.position) / Time.fixedDeltaTime;

            body.MovePosition(next);
            CarryTheWizard(velocity);
        }

        public bool TrySleep(float seconds)
        {
            if (!canSleep || seconds <= 0f)
                return false;

            asleepUntil = Time.time + seconds;

            ShowLook(asleepLook, true);
            CancelInvoke(nameof(WakeUp));
            Invoke(nameof(WakeUp), seconds);
            return true;
        }

        void MoveAlongThePath()
        {
            if (pauseLeft > 0f)
            {
                pauseLeft -= Time.fixedDeltaTime;
                return;
            }

            float end = isHeadingOut ? 1f : 0f;
            along = Mathf.MoveTowards(along, end, speed * Time.fixedDeltaTime / PathLength);

            if (Mathf.Approximately(along, end))
                TurnAround();
        }

        void TurnAround()
        {
            isHeadingOut = !isHeadingOut;
            pauseLeft = pauseSeconds;
        }

        void CarryTheWizard(Vector2 velocity)
        {
            PlayerCharacter wizard = PlayerCharacter.Instance;

            if (wizard != null && IsStoodOnBy(wizard))
                wizard.Logic.RideAlong(velocity);
        }

        bool IsStoodOnBy(PlayerCharacter wizard)
        {
            Collider2D underFoot = wizard.Logic.movement.StandingOn;
            return underFoot != null && underFoot.attachedRigidbody == body;
        }

        Vector2 PointAlong(float howFar) => start + travel * howFar;

        void PlaceAt(Vector2 point)
        {
            body.position = point;
            transform.position = new Vector3(point.x, point.y, transform.position.z);
        }

        void WarnIfNotOnGround()
        {
            if (gameObject.layer == Layers.Ground)
                return;

            Debug.LogWarning($"{name} is a Moving Platform off the Ground layer, so it will " +
                             "not carry the wizard.", this);
        }

        void WakeUp() => ShowLook(asleepLook, false);

        static void ShowLook(GameObject look, bool isShown)
        {
            if (look != null)
                look.SetActive(isShown);
        }

        void OnDrawGizmos()
        {
            Vector2 farEnd = PathStart + travel;

            Gizmos.color = PathColour;
            Gizmos.DrawLine(PathStart, farEnd);

            var shape = GetComponent<Collider2D>();

            if (shape == null)
                return;

            Bounds box = shape.bounds;
            Gizmos.DrawWireCube(farEnd + ((Vector2)box.center - CurrentPosition), box.size);
        }
    }
}
