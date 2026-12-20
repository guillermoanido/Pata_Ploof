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

        [Tooltip("The card itself. Clicking it with the mouse picks the spell to move between " +
                 "slots. A controller or the keyboard never stops on it: they stop on the Action " +
                 "button instead.")]
        public Button button;

        [Tooltip("The spell's picture, exactly as placed: each card can have its own art. A " +
                 "slot holding this spell shows the same picture.")]
        public Image icon;

        [Tooltip("Shown while the spell has not been found in the tower yet, for example a " +
                 "padlock over the icon. A child object, switched on and off.")]
        public GameObject lockedLook;

        [Tooltip("Shown while the spell sits in one of the slots. A child object, switched on " +
                 "and off.")]
        public GameObject equippedLook;

        [Tooltip("Inside the Equipped Look: which button the spell is on, as a picture.")]
        public ButtonPrompt equippedPrompt;

        [Tooltip("The spell's name. Its Localized Text names the line in Game Text and shows " +
                 "the English and Spanish to edit. The slots show this name too while the spell " +
                 "sits in one.")]
        public TextMeshProUGUI nameLabel;

        [Tooltip("One pip per rank the spell can reach, filled up to the rank it has.")]
        public BlipRow pips = new BlipRow();

        [Tooltip("The one line the game writes on the card: what the next upgrade gives. It is " +
                 "hidden while there is no upgrade to buy. Everything else on the card - the " +
                 "name and the description - shows exactly what you typed.")]
        public TextMeshProUGUI nextUpgrade;

        [Tooltip("Upgrade button, and the card's one stop for a controller or the keyboard: " +
                 "confirm buys the next upgrade, a spell button (LB, X, RB, Y) puts the spell on " +
                 "that button. It is greyed while the upgrade costs more than you have, reads " +
                 "Mastered or Learned once there is nothing left to buy, and says to find the " +
                 "spell in the tower while it is still locked, but the cursor still stops on it. " +
                 "With cheats on (M) pressing it on a locked spell learns it, for testing.")]
        public Button action;
    }
}
