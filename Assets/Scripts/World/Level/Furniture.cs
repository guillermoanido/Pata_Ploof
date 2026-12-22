using UnityEngine;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Furniture : MonoBehaviour
    {
        [Header("Star Slap")]
        [Tooltip("Upward speed a Star Slap adds, in boxes per second; the Rigidbody 2D's Mass " +
                 "sets how far it goes.")]
        [Min(0f)] [SerializeField] float hop = 2f;

        [Tooltip("Spin a slap gives, in degrees per second; 0 keeps it upright.")]
        [Min(0f)] [SerializeField] float spin = 180f;

        Rigidbody2D body;

        void Awake() => body = GetComponent<Rigidbody2D>();

        public void TakeSlap(Vector2 impulse)
        {
            body.AddForce(impulse, ForceMode2D.Impulse);
            body.linearVelocityY += hop;
            body.angularVelocity = -Mathf.Sign(impulse.x) * spin;
        }
    }
}
