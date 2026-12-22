using FallingWizard.Player;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FallingWizard.World
{
    [RequireComponent(typeof(PixelPerfectCamera))]
    public class FollowCamera : MonoBehaviour
    {
        const float ShortestSmoothTime = 0.01f;

        [Header("Follow")]
        [Tooltip("Where the camera sits from the wizard, in boxes; a positive Y shows the wizard " +
                 "lower on screen.")]
        [SerializeField] Vector2 offset = Vector2.zero;

        [Tooltip("Seconds the camera takes to catch up; lower is snappier.")]
        [Min(0f)] [SerializeField] float smoothTime = 0.18f;

        [Header("Peeking")]
        [Tooltip("How far the camera drops, in boxes, while the wizard looks over an edge.")]
        [Min(0f)] [SerializeField] float peekDistance = 4f;

        [Tooltip("Seconds the camera takes to drop into a peek and come back.")]
        [Min(0f)] [SerializeField] float peekSmoothTime = 0.35f;

        [Header("Looking Ahead While Falling")]
        [Tooltip("Seconds of fall the camera looks ahead, so faster falls show more of what is " +
                 "coming; 0 turns it off.")]
        [Min(0f)] [SerializeField] float lookAheadSeconds = 0.45f;

        [Tooltip("The furthest the camera drops below a falling wizard, in boxes, of a screen " +
                 "about 11 boxes tall.")]
        [Min(0f)] [SerializeField] float lookAheadLimit = 6f;

        [Tooltip("Seconds the camera takes to ease into looking ahead and back out after landing.")]
        [Min(ShortestSmoothTime)] [SerializeField] float lookAheadSmoothTime = 0.3f;

        PixelPerfectCamera pixelPerfect;
        Vector3 smoothPosition;
        Vector3 followVelocity;
        float peekDrop;
        float peekVelocity;
        float fallDrop;
        float fallDropVelocity;

        void Awake()
        {
            pixelPerfect = GetComponent<PixelPerfectCamera>();
            smoothPosition = transform.position;
        }

        void Start()
        {
            PlayerCharacter target = PlayerCharacter.Instance;

            if (target == null || !target.HasComeBack)
                return;

            smoothPosition = new Vector3(target.transform.position.x + offset.x,
                target.transform.position.y + offset.y, transform.position.z);
            transform.position = smoothPosition;
        }

        void LateUpdate()
        {
            PlayerCharacter target = PlayerCharacter.Instance;
            if (target == null || !target.Logic.health.IsAlive)
                return;

            float drop = FindDrop(target.Logic);

            Vector3 wantedPosition = new Vector3(
                target.transform.position.x + offset.x,
                target.transform.position.y + offset.y - drop,
                transform.position.z);

            smoothPosition = Vector3.SmoothDamp(smoothPosition, wantedPosition,
                ref followVelocity, smoothTime);

            transform.position = StayWholePixelsFrom(target.transform.position);
        }

        float FindDrop(PlayerLogic wizard)
        {
            float wantedPeek = wizard.IsPeeking ? peekDistance : 0f;
            peekDrop = Mathf.SmoothDamp(peekDrop, wantedPeek, ref peekVelocity, peekSmoothTime);

            float wantedFallDrop = FindFallLookAhead(wizard);
            fallDrop = Mathf.SmoothDamp(fallDrop, wantedFallDrop, ref fallDropVelocity,
                lookAheadSmoothTime);

            return Mathf.Max(peekDrop, fallDrop);
        }

        float FindFallLookAhead(PlayerLogic wizard)
        {
            bool isFree = wizard.State == PlayerState.Normal || wizard.State == PlayerState.Ragdoll;
            float fallSpeed = -wizard.movement.Velocity.y;

            if (!isFree || wizard.movement.IsGrounded || fallSpeed <= 0f)
                return 0f;

            return Mathf.Min(fallSpeed * lookAheadSeconds, lookAheadLimit);
        }

        Vector3 StayWholePixelsFrom(Vector3 wizard)
        {
            if (!pixelPerfect.enabled)
                return smoothPosition;

            Vector3 position = wizard + pixelPerfect.RoundToPixel(smoothPosition - wizard);
            position.z = smoothPosition.z;
            return position;
        }
    }
}
