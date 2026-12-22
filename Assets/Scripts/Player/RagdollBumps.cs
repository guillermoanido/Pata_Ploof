using UnityEngine;

namespace FallingWizard.Player
{
    [RequireComponent(typeof(PlayerCharacter))]
    public class RagdollBumps : MonoBehaviour
    {
        [Header("Effect")]
        [Tooltip("Spawned where the tumbling wizard bumps into things, such as Ragdoll Bump Stars; empty for none.")]
        [SerializeField] private GameObject bumpEffect;

        [Tooltip("Seconds before each spawned effect is cleared away; keep it longer than the effect lasts.")]
        [SerializeField, Min(0f)] private float secondsToKeepEachBump = 2f;

        [Header("When")]
        [Tooltip("Slowest hit that still makes stars, in boxes per second; wall bounces always count.")]
        [SerializeField, Min(0f)] private float minimumBumpSpeed = 3f;

        [Tooltip("Shortest gap between two bursts, in seconds.")]
        [SerializeField, Min(0f)] private float secondsBetweenBumps = 0.15f;

        PlayerCharacter wizard;
        float nextBumpAllowedAt;

        bool IsTumbling => wizard.Logic.State == PlayerState.Ragdoll;

        void Awake() => wizard = GetComponent<PlayerCharacter>();

        void OnEnable() => wizard.Logic.Tumble.BouncedOffAWall += BumpAt;

        void OnDisable() => wizard.Logic.Tumble.BouncedOffAWall -= BumpAt;

        void OnCollisionEnter2D(Collision2D collision)
        {
            if (!IsTumbling || collision.contactCount == 0)
                return;

            if (collision.relativeVelocity.magnitude >= minimumBumpSpeed)
                BumpAt(collision.GetContact(0).point);
        }

        void BumpAt(Vector2 point)
        {
            if (bumpEffect == null || Time.time < nextBumpAllowedAt)
                return;

            nextBumpAllowedAt = Time.time + secondsBetweenBumps;

            GameObject bump = Instantiate(bumpEffect, point, Quaternion.identity);
            Destroy(bump, secondsToKeepEachBump);
        }
    }
}
