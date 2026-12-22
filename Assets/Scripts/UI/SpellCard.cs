using FallingWizard.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class SpellCard : MonoBehaviour
    {
        [Tooltip("The spell this card is for. Drag its asset in from Assets/Abilities. A card " +
                 "with no spell is hidden while the game runs.")]
        public Ability spell;

        [Tooltip("The card; clicking it picks the spell to move between slots.")]
        public Button button;

        [Tooltip("The spell's picture, exactly as placed: each card can have its own art. A " +
                 "slot holding this spell shows the same picture.")]
        public Image icon;

        [Tooltip("Greys the card out while the spell has not been found yet.")]
        public GameObject lockedLook;

        [Tooltip("Shown while the spell sits in one of the slots. A child object, switched on " +
                 "and off.")]
        public GameObject equippedLook;

        [Tooltip("Inside the Equipped Look: which button the spell is on, as a picture.")]
        public ButtonPrompt equippedPrompt;

        [Tooltip("The spell's name, also shown on its slot.")]
        public TextMeshProUGUI nameLabel;

        [Tooltip("One pip per rank the spell can reach, filled up to the rank it has.")]
        public BlipRow pips = new BlipRow();

        [Tooltip("What the next upgrade gives; hidden when there is none.")]
        public TextMeshProUGUI nextUpgrade;

        [Tooltip("The upgrade button and the card's controller stop: confirm buys, a spell " +
                 "button equips.")]
        public Button action;
    }
}
