using FallingWizard.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class HudSlot : MonoBehaviour
    {
        [Tooltip("Shows the spell's icon, or this Image's own sprite while the slot is empty.")]
        [SerializeField] Image icon;

        [Tooltip("A Filled Image wiped over the icon while the spell runs and cools down.")]
        [SerializeField] Image charge;

        [Tooltip("The button to press, hidden for passive spells.")]
        [SerializeField] ButtonPrompt prompt;

        [Tooltip("One blip per cast left this level, for spells with only so many casts.")]
        [SerializeField] BlipRow charges = new BlipRow();

        InputAction shownAction;
        Sprite emptyIcon;

        void Awake()
        {
            if (icon != null)
                emptyIcon = icon.sprite;
        }

        public void Show(PlayerLogic.Spellbook.Slot slot, PlayerHud hud, PlayerLogic wizard)
        {
            bool isFilled = slot.Ability != null;

            ShowButton(slot, hud.IsShowingButtons);

            gameObject.SetActive(isFilled || hud.IsShowingEmptySlots);

            if (!gameObject.activeSelf)
                return;

            ShowIcon(slot, hud, wizard, isFilled);
            ShowCharges(slot, isFilled);
            ShowCharge(slot, hud, wizard, isFilled);
        }

        void ShowButton(PlayerLogic.Spellbook.Slot slot, bool isShowingButtons)
        {
            if (prompt == null)
                return;

            bool isPassive = slot.Ability != null && slot.Ability.IsPassive;
            bool isWanted = isShowingButtons && slot.Action != null && !isPassive;

            prompt.gameObject.SetActive(isWanted);

            if (!isWanted || slot.Action == shownAction)
                return;

            shownAction = slot.Action;
            prompt.Show(slot.Action);
        }

        void ShowIcon(PlayerLogic.Spellbook.Slot slot, PlayerHud hud, PlayerLogic wizard,
            bool isFilled)
        {
            if (icon == null)
                return;

            icon.sprite = isFilled ? slot.Ability.IconFor(wizard) : emptyIcon;

            Color tint = PickIconTint(slot, hud, wizard, isFilled);

            icon.color = isFilled ? tint * slot.Ability.IconTintFor(wizard) : tint;
        }

        static Color PickIconTint(PlayerLogic.Spellbook.Slot slot, PlayerHud hud, PlayerLogic wizard,
            bool isFilled)
        {
            if (!isFilled)
                return hud.EmptyTint;

            return wizard.spellbook.IsReadyToCast(slot) ? hud.ReadyTint : hud.NotReadyTint;
        }

        void ShowCharges(PlayerLogic.Spellbook.Slot slot, bool isFilled)
        {
            bool isCounted = isFilled && slot.MaxUses > 0;

            charges.Show(isCounted ? slot.MaxUses : 0, slot.UsesLeft);
        }

        void ShowCharge(PlayerLogic.Spellbook.Slot slot, PlayerHud hud, PlayerLogic wizard,
            bool isFilled)
        {
            if (charge == null)
                return;

            float windup = isFilled ? slot.Ability.ChargeFor(wizard) : Ability.NotCharging;
            bool isWindingUp = windup >= 0f;

            float fill = isWindingUp ? windup : MeasureRunOrCooldown(slot);

            charge.color = isWindingUp ? hud.WindupTint : hud.ChargeTint;
            charge.enabled = isFilled && fill > 0f;
            charge.fillAmount = fill;
        }

        static float MeasureRunOrCooldown(PlayerLogic.Spellbook.Slot slot)
        {
            if (slot.IsLit)
                return slot.LitProgress;

            if (slot.CooldownLeft > 0f)
                return slot.CooldownProgress;

            return 0f;
        }
    }
}
