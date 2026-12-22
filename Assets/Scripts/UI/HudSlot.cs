using System;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class HudSlot : MonoBehaviour
    {
        [Header("Rig")]
        [Tooltip("The spell's own icon goes here. Whatever sprite you give it on the template is " +
                 "what an empty slot shows.")]
        public Image icon;

        [Tooltip("Drawn over the icon while the spell runs and cools down. Must be a Filled " +
                 "Image.")]
        public Image charge;

        [Tooltip("The button to press, shown as a picture from Resources/Button Icons. Hidden for " +
                 "passive spells, which have no button.")]
        public ButtonPrompt prompt;

        [Tooltip("One blip per cast left this level, for a spell that only has so many. Nothing " +
                 "shows for spells without a limit.")]
        public BlipRow charges = new BlipRow();

        [NonSerialized] InputAction shownAction;
        [NonSerialized] Sprite emptyIcon;

        void Awake()
        {
            if (icon != null)
                emptyIcon = icon.sprite;
        }

        public void Show(PlayerLogic.Spellbook.Slot slot, PlayerHud hud, PlayerLogic wizard)
        {
            bool isFilled = slot.Ability != null;

            ShowButton(slot, hud.showButtons);

            gameObject.SetActive(isFilled || hud.showEmptySlots);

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

        Color PickIconTint(PlayerLogic.Spellbook.Slot slot, PlayerHud hud, PlayerLogic wizard,
            bool isFilled)
        {
            if (!isFilled)
                return hud.emptyTint;

            if (wizard.spellbook.IsReadyToCast(slot))
                return hud.readyTint;

            return hud.notReadyTint;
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

            charge.color = isWindingUp ? hud.windupTint : hud.chargeTint;
            charge.enabled = isFilled && fill > 0f;
            charge.fillAmount = fill;
        }

        float MeasureRunOrCooldown(PlayerLogic.Spellbook.Slot slot)
        {
            if (slot.IsLit)
                return slot.LitProgress;

            if (slot.CooldownLeft > 0f)
                return slot.CooldownProgress;

            return 0f;
        }
    }
}
