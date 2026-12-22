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

        [Header("Rig")]
        [Tooltip("Spell slots are laid out under here, in spellbook order.")]
        public RectTransform spellBar;

        [Tooltip("One spell slot, copied per button where the template sits.")]
        public HudSlot slotTemplate;

        [Header("Knowledge")]
        [Tooltip("The Knowledge counter. Empty for none.")]
        public GameObject knowledgeCounter;

        [Tooltip("The digits that read out how much Knowledge is in the purse, drawn with the " +
                 "same digit art as the timed reward clock.")]
        public DigitRow knowledgeDigits = new DigitRow();

        [Header("Potions")]
        [Tooltip("The potion counter. Empty for none.")]
        public GameObject potionCounter;

        [Header("Spells")]
        [Tooltip("Draw a dimmed slot for an empty button, so the bar never shifts around and the " +
                 "player can see there is room for more.")]
        public bool showEmptySlots = true;

        [Tooltip("Shows each spell's button under its slot, for the device in use.")]
        public bool showButtons = true;

        public Color emptyTint = new Color(1f, 1f, 1f, 0.18f);
        public Color readyTint = Color.white;
        public Color notReadyTint = new Color(1f, 1f, 1f, 0.45f);

        [Tooltip("Wipe drawn over a spell while it is running or cooling down.")]
        public Color chargeTint = new Color(0.25f, 0.65f, 1f, 0.55f);

        [Tooltip("The wipe colour while a spell is winding up.")]
        public Color windupTint = new Color(1f, 0.85f, 0.35f, 0.7f);

        [Header("Health")]
        [Tooltip("One health blip, copied per heart where the template sits. Empty for no health " +
                 "bar.")]
        public Image blipTemplate;

        [Tooltip("The blip for a golden heart; place it after the ordinary one. Empty uses the " +
                 "ordinary one.")]
        public Image goldenBlipTemplate;

        [Tooltip("Colour of a blip for a heart already lost. Hearts still held show the sprite " +
                 "exactly as drawn.")]
        public Color lostTint = new Color(0.35f, 0.18f, 0.28f, 1f);

        [Header("Pace")]
        [Tooltip("The pace sign. Empty for none.")]
        public GameObject paceSign;

        [Tooltip("A child of the pace sign shown while the wizard runs, which is how they start. " +
                 "Your own art - a boot with speed lines, say.")]
        public GameObject runningLook;

        [Tooltip("A child of the pace sign shown instead while walk mode is on. Your own art - " +
                 "the same boot standing still, say.")]
        public GameObject walkingLook;

        readonly List<HudSlot> slots = new List<HudSlot>();
        readonly List<Image> blips = new List<Image>();

        PlayerCharacter boundWizard;
        int builtVersion = NotBuilt;
        int goldenBlips;

        void Awake()
        {
            if (slotTemplate != null)
                slotTemplate.gameObject.SetActive(false);

            if (blipTemplate != null)
                blipTemplate.gameObject.SetActive(false);

            if (goldenBlipTemplate != null)
                goldenBlipTemplate.gameObject.SetActive(false);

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
            {
                HudSlot slot = Instantiate(slotTemplate, spellBar);
                slot.transform.SetSiblingIndex(slotTemplate.transform.GetSiblingIndex());
                Ability spell = spellbookSlots[i].Ability;

                slot.gameObject.name = spell != null ? spell.displayName : $"Spell {i + 1}";
                slot.gameObject.SetActive(true);
                slots.Add(slot);
            }
        }

        void ClearSpellBar()
        {
            foreach (HudSlot slot in slots)
                Destroy(slot.gameObject);

            slots.Clear();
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
