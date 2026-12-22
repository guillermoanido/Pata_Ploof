using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class PlayerHud : MonoBehaviour
    {
        const int NotBuilt = -1;

        [Header("Spells")]
        [Tooltip("Draws a dimmed slot for an empty spell button, so the bar never shifts.")]
        [SerializeField] bool showEmptySlots = true;

        [Tooltip("Shows each spell's button under its slot, for the device in use.")]
        [SerializeField] bool showButtons = true;

        [Tooltip("Tint of an empty slot's icon.")]
        [SerializeField] Color emptyTint = new Color(1f, 1f, 1f, 0.18f);

        [Tooltip("Tint of a spell's icon while it can be cast.")]
        [SerializeField] Color readyTint = Color.white;

        [Tooltip("Tint of a spell's icon while it cannot be cast yet.")]
        [SerializeField] Color notReadyTint = new Color(1f, 1f, 1f, 0.45f);

        [Tooltip("Colour of the wipe over a spell while it runs or cools down.")]
        [SerializeField] Color chargeTint = new Color(0.25f, 0.65f, 1f, 0.55f);

        [Tooltip("Colour of the wipe over a spell while it winds up.")]
        [SerializeField] Color windupTint = new Color(1f, 0.85f, 0.35f, 0.7f);

        [Header("Health")]
        [Tooltip("Colour of a blip for a heart already lost; held hearts show as drawn.")]
        [SerializeField] Color lostTint = new Color(0.35f, 0.18f, 0.28f, 1f);

        [Tooltip("One health blip, copied once per heart; empty for no health bar.")]
        [SerializeField] Image blipTemplate;

        [Tooltip("The blip for a golden heart; empty uses the ordinary one.")]
        [SerializeField] Image goldenBlipTemplate;

        [Header("Counters")]
        [Tooltip("The Knowledge counter; empty for none.")]
        [SerializeField] GameObject knowledgeCounter;

        [Tooltip("The digits that read out the Knowledge in the purse.")]
        [SerializeField] DigitRow knowledgeDigits = new DigitRow();

        [Tooltip("The potion counter; empty for none.")]
        [SerializeField] GameObject potionCounter;

        [Header("Pace")]
        [Tooltip("The sign that shows whether the wizard runs or walks; empty for none.")]
        [SerializeField] GameObject paceSign;

        [Tooltip("Child of the pace sign shown while the wizard runs.")]
        [SerializeField] GameObject runningLook;

        [Tooltip("Child of the pace sign shown while walk mode is on.")]
        [SerializeField] GameObject walkingLook;

        [Header("Rig")]
        [Tooltip("Spell slots are laid out under here, in spellbook order.")]
        [SerializeField] RectTransform spellBar;

        [Tooltip("One spell slot, copied once per spell button.")]
        [SerializeField] HudSlot slotTemplate;

        readonly List<HudSlot> slots = new List<HudSlot>();
        readonly List<Image> blips = new List<Image>();

        PlayerCharacter boundWizard;
        int builtVersion = NotBuilt;
        int goldenBlips;

        public bool IsShowingEmptySlots => showEmptySlots;

        public bool IsShowingButtons => showButtons;

        public Color EmptyTint => emptyTint;

        public Color ReadyTint => readyTint;

        public Color NotReadyTint => notReadyTint;

        public Color ChargeTint => chargeTint;

        public Color WindupTint => windupTint;

        void Awake()
        {
            HideTemplate(slotTemplate);
            HideTemplate(blipTemplate);
            HideTemplate(goldenBlipTemplate);

            if (spellBar == null || slotTemplate == null)
                Debug.LogError("The HUD needs a spell bar with a switched-off HudSlot to copy.",
                               this);
        }

        void LateUpdate()
        {
            BindToCurrentWizard();

            bool isShowing = boundWizard != null;

            if (spellBar != null)
                spellBar.gameObject.SetActive(isShowing);

            ShowKnowledge(isShowing);
            ShowPotions(isShowing);
            ShowHealthBar(isShowing);
            ShowPace(isShowing);

            if (!isShowing)
                return;

            RebuildSpellBarIfChanged();
            RefreshSpells();
            ShowHealth(boundWizard.Logic.health);
        }

        static void HideTemplate(Component template)
        {
            if (template != null)
                template.gameObject.SetActive(false);
        }

        void BindToCurrentWizard()
        {
            PlayerCharacter wizard = PlayerCharacter.Instance;

            if (wizard == boundWizard)
                return;

            boundWizard = wizard;
            builtVersion = NotBuilt;
        }

        void ShowKnowledge(bool isShowing)
        {
            if (knowledgeCounter != null)
                knowledgeCounter.SetActive(isShowing);

            if (isShowing)
                knowledgeDigits.Show(Progress.Scrap);
        }

        void ShowPotions(bool isShowing)
        {
            if (potionCounter != null)
                potionCounter.SetActive(isShowing && PotionHunt.Total > 0);
        }

        void ShowHealthBar(bool isShowing)
        {
            if (blipTemplate != null)
                blipTemplate.transform.parent.gameObject.SetActive(isShowing);
        }

        void ShowPace(bool isShowing)
        {
            bool isWalking = isShowing && boundWizard.Logic.Steering.IsWalking;

            Show(paceSign, isShowing);
            Show(runningLook, isShowing && !isWalking);
            Show(walkingLook, isWalking);
        }

        static void Show(GameObject look, bool isShown)
        {
            if (look != null && look.activeSelf != isShown)
                look.SetActive(isShown);
        }

        void RebuildSpellBarIfChanged()
        {
            if (builtVersion == boundWizard.Logic.spellbook.Version)
                return;

            builtVersion = boundWizard.Logic.spellbook.Version;
            BuildSpellBar();
        }

        void BuildSpellBar()
        {
            if (spellBar == null || slotTemplate == null)
                return;

            ClearSpellBar();

            IReadOnlyList<PlayerLogic.Spellbook.Slot> spellbookSlots =
                boundWizard.Logic.spellbook.Slots;

            for (int i = 0; i < spellbookSlots.Count; i++)
                slots.Add(CopySlotFor(spellbookSlots[i].Ability, i));
        }

        void ClearSpellBar()
        {
            foreach (HudSlot slot in slots)
                Destroy(slot.gameObject);

            slots.Clear();
        }

        HudSlot CopySlotFor(Ability spell, int index)
        {
            HudSlot slot = Instantiate(slotTemplate, spellBar);

            slot.transform.SetSiblingIndex(slotTemplate.transform.GetSiblingIndex());
            slot.gameObject.name = spell != null ? spell.Name : $"Spell {index + 1}";
            slot.gameObject.SetActive(true);

            return slot;
        }

        void RefreshSpells()
        {
            IReadOnlyList<PlayerLogic.Spellbook.Slot> spellbookSlots =
                boundWizard.Logic.spellbook.Slots;

            for (int i = 0; i < slots.Count && i < spellbookSlots.Count; i++)
                slots[i].Show(spellbookSlots[i], this, boundWizard.Logic);
        }

        void ShowHealth(PlayerLogic.Health health)
        {
            if (blipTemplate == null)
                return;

            if (blips.Count != health.Max || goldenBlips != health.Golden)
                BuildBlips(health.Max - health.Golden, health.Golden);

            for (int i = 0; i < blips.Count; i++)
                blips[i].color = i < health.Current ? Color.white : lostTint;
        }

        void BuildBlips(int ordinary, int golden)
        {
            foreach (Image blip in blips)
                Destroy(blip.gameObject);

            blips.Clear();
            goldenBlips = golden;

            AddBlips(blipTemplate, ordinary);
            AddBlips(goldenBlipTemplate != null ? goldenBlipTemplate : blipTemplate, golden);
        }

        void AddBlips(Image template, int count)
        {
            for (int i = 0; i < count; i++)
                blips.Add(Ui.CopyOf(template.gameObject).GetComponent<Image>());
        }
    }
}
