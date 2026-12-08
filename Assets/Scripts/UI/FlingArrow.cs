using UnityEngine;

namespace FallingWizard.UI
{
    public class FlingArrow : MonoBehaviour
    {
        [Tooltip("The summoned hand, switched on while you aim and off when the throw goes or " +
                 "is dropped. Keep it under the wizard's Visual so it turns with them. Each time " +
                 "it switches on its Animator starts over, so the summon plays and then the hold " +
                 "loops. Leave empty for no hand.")]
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

            SwitchHand(true);
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            SwitchHand(false);
            gameObject.SetActive(false);
        }

        void SwitchHand(bool isOn)
        {
            if (handLook != null && handLook.activeSelf != isOn)
                handLook.SetActive(isOn);
        }
    }
}
