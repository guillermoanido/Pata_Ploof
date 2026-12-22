using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.Player;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class SpellCard : MonoBehaviour
    {
        [Header("Spell")]
        [Tooltip("The spell this card is for; a card with no spell is hidden in play.")]
        [SerializeField] Ability spell;

        [Header("Looks")]
        [Tooltip("Shown over the card while the spell has not been found yet.")]
        [SerializeField] GameObject lockedLook;

        [Tooltip("Shown while the spell sits in one of the slots.")]
        [SerializeField] GameObject equippedLook;

        [Header("Rig")]
        [Tooltip("The card itself; clicking it picks the spell to move between slots.")]
        [SerializeField] Button button;

        [Tooltip("The upgrade button, which is also where the controller cursor stops.")]
        [SerializeField] Button action;

        [Tooltip("The spell's picture, which its slot copies.")]
        [SerializeField] Image icon;

        [Tooltip("The spell's name, which its slot copies.")]
        [SerializeField] TextMeshProUGUI nameLabel;

        [Tooltip("Inside the Equipped Look: the button the spell is on.")]
        [SerializeField] ButtonPrompt equippedPrompt;

        [Tooltip("One pip per rank the spell can reach, filled up to its rank.")]
        [SerializeField] BlipRow pips = new BlipRow();

        [Tooltip("What the next upgrade gives; hidden when there is none.")]
        [SerializeField] TextMeshProUGUI nextUpgrade;

        public Ability Spell => spell;

        public Button PickButton => button;

        public Button ActionButton => action;

        public bool HasSpell => spell != null;

        public string SpellName => nameLabel != null ? nameLabel.text : spell.Name;

        public Sprite Picture => icon != null && icon.sprite != null ? icon.sprite : spell.Icon;

        public bool IsSelected(GameObject selected) =>
            selected != null && (action.gameObject == selected || button.gameObject == selected);

        public void Show(bool isEquipped, InputAction equippedOn)
        {
            bool isOwned = Progress.Owns(spell.Key);
            int rank = Progress.Rank(spell.Key);

            button.interactable = isOwned;

            ShowLook(lockedLook, !isOwned);
            ShowEquipped(isEquipped, equippedOn);

            pips.Show(spell.HasUpgrades ? spell.MaxRank : 0, rank);

            ShowNextUpgrade(isOwned, rank);
            ShowAction(isOwned, rank);
        }

        void ShowEquipped(bool isEquipped, InputAction equippedOn)
        {
            ShowLook(equippedLook, isEquipped);

            if (isEquipped && equippedPrompt != null)
                equippedPrompt.Show(equippedOn);
        }

        void ShowNextUpgrade(bool isOwned, int rank)
        {
            if (nextUpgrade == null)
                return;

            bool hasOne = isOwned && spell.NextUpgrade(rank) != null;

            nextUpgrade.gameObject.SetActive(hasOne);

            if (hasOne)
                nextUpgrade.text = Loc.Format(Loc.Keys.SkillNext, spell.UpgradeDescription(rank));
        }

        void ShowAction(bool isOwned, int rank)
        {
            if (!isOwned)
            {
                action.interactable = Progress.IsSpendingFree;
                Ui.Retext(action, Loc.Get(Loc.Keys.SkillFind));
                return;
            }

            Ability.Upgrade upgrade = spell.NextUpgrade(rank);

            if (upgrade == null)
            {
                action.interactable = false;
                string doneKey = spell.HasUpgrades ? Loc.Keys.SkillMastered : Loc.Keys.SkillLearned;
                Ui.Retext(action, Loc.Get(doneKey));
                return;
            }

            ShowPrice(rank, upgrade.Cost);
        }

        void ShowPrice(int rank, int cost)
        {
            bool canAfford = Progress.CanAfford(cost);

            action.interactable = canAfford;
            Ui.Retext(action, canAfford
                ? $"{spell.UpgradeTitle(rank)} - {cost}"
                : Loc.Format(Loc.Keys.SkillPrice, cost));
        }

        static void ShowLook(GameObject look, bool isShown)
        {
            if (look != null)
                look.SetActive(isShown);
        }
    }
}
