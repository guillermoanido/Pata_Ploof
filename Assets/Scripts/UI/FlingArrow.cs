using UnityEngine;

namespace FallingWizard.UI
{
    public class FlingArrow : MonoBehaviour
    {
        [Tooltip("Switched on while the throw would carry you through a hazard, and off " +
                 "otherwise - for example a red copy of the arrow placed as a child of this one. " +
                 "Leave empty for no warning.")]
        public GameObject dangerLook;

        [Tooltip("The summoned hand, switched on while you aim and off when the throw goes or " +
                 "is dropped. Keep it under the wizard's Visual so it turns with them. Each time " +
                 "it switches on its Animator starts over, so the summon plays and then the hold " +
                 "loops. Leave empty for no hand.")]
        public GameObject handLook;

        public void Show(Vector2 from, Vector2 direction, bool hazard)
        {
            if (direction.sqrMagnitude <= Mathf.Epsilon)
            {
                Hide();
                return;
            }

            float turn = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            transform.SetPositionAndRotation(from, Quaternion.Euler(0f, 0f, turn));

            if (dangerLook != null)
                dangerLook.SetActive(hazard);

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
