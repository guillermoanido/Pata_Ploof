using UnityEngine;

namespace FallingWizard.UI
{
    public class FlingArrow : MonoBehaviour
    {
        const float Mirrored = -1f;

        [Tooltip("The summoned hand, switched on while you aim and off when the throw goes or " +
                 "is dropped. Keep it under this arrow, behind the wizard (a negative X) and " +
                 "drawn pointing right: the arrow turns with the aim, so the hand always sits on " +
                 "the far side and points where the throw will send you. Each time it switches " +
                 "on its Animator starts over, so the summon plays and then the hold loops. " +
                 "Leave empty for no hand.")]
        public GameObject handLook;

        public void Show(Vector2 from, Vector2 direction)
        {
            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                Hide();
                return;
            }

            float turn = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.SetPositionAndRotation(from, Quaternion.Euler(0f, 0f, turn));
            KeepUpright(direction);

            SwitchHand(true);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            SwitchHand(false);
            gameObject.SetActive(false);
        }

        void KeepUpright(Vector2 direction)
        {
            Vector3 scale = Vector3.one;

            if (direction.x < 0f)
                scale.y = Mirrored;

            transform.localScale = scale;
        }

        void SwitchHand(bool isOn)
        {
            if (handLook != null && handLook.activeSelf != isOn)
                handLook.SetActive(isOn);
        }
    }
}
