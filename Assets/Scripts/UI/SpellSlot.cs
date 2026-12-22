using FallingWizard.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class SpellSlot : MonoBehaviour
    {
        [Tooltip("Puts the picked spell in this slot; slots count in their order under Slots.")]
        [SerializeField] Button plate;

        [Tooltip("The spell in the slot, hidden while the slot is empty.")]
        [SerializeField] Image icon;

        [Tooltip("The button this slot is on.")]
        [SerializeField] ButtonPrompt prompt;

        [Tooltip("The name of the spell in the slot.")]
        [SerializeField] TextMeshProUGUI caption;

        public Button Plate => plate;

        public void Show(Ability held, SpellCard heldCard, InputAction button)
        {
            Sprite picture = PictureOf(held, heldCard);

            plate.interactable = held == null || !held.IsLocked;

            icon.gameObject.SetActive(picture != null);
            icon.sprite = picture;

            if (prompt != null)
                prompt.Show(button);

            caption.text = NameOf(held, heldCard);
        }

        static Sprite PictureOf(Ability held, SpellCard heldCard)
        {
            if (held == null)
                return null;

            return heldCard != null ? heldCard.Picture : held.Icon;
        }

        static string NameOf(Ability held, SpellCard heldCard)
        {
            if (held == null)
                return string.Empty;

            return heldCard != null ? heldCard.SpellName : held.Name;
        }
    }
}
