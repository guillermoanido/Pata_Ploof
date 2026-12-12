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

        [Tooltip("One spell slot, copied once per button. Restyle this and they all follow. Each " +
                 "copy goes where the template sits in the spell bar, so anything placed after " +
                 "the template - like the bar's right end - stays at the end as the bar grows.")]
        public HudSlot slotTemplate;

        [Header("Knowledge")]
        [Tooltip("The Knowledge counter: the book icon and the digits beside it, under one " +
                 "object. It is switched off while there is no wizard. Leave it empty for no " +
                 "counter.")]
        public GameObject knowledgeCounter;

        [Tooltip("The digits that read out how much Knowledge is in the purse, drawn with the " +
                 "same digit art as the timed reward clock.")]
        public DigitRow knowledgeDigits = new DigitRow();

        [Header("Spells")]
        [Tooltip("Draw a dimmed slot for an empty button, so the bar never shifts around and the " +
                 "player can see there is room for more.")]
        public bool showEmptySlots = true;

        [Tooltip("Show the button under each spell, as a picture from Resources/Button Icons. It " +
                 "follows whichever device is in use, so it shows the E key on a keyboard and the " +
                 "pad button on a controller without anyone touching a setting.")]
        public bool showButtons = true;

        public Color emptyTint = new Color(1f, 1f, 1f, 0.18f);
        public Color readyTint = Color.white;
        public Color notReadyTint = new Color(1f, 1f, 1f, 0.45f);

        [Tooltip("Wipe drawn over a spell while it is running or cooling down.")]
        public Color chargeTint = new Color(0.25f, 0.65f, 1f, 0.55f);

        [Tooltip("The same wipe, while a spell is being WOUND UP rather than recovering. A " +
                 "different colour because the two mean opposite things: one is filling up to " +
                 "something you choose to release, the other is draining back to ready.")]
        public Color windupTint = new Color(1f, 0.85f, 0.35f, 0.7f);

        [Header("Health")]
        [Tooltip("One health blip, copied once per heart the wizard can have, and placed where " +
                 "this template sits - so the hat before it stays in front. The template itself " +
                 "stays switched off. Leave it empty for no health bar.")]
        public Image blipTemplate;

        [Tooltip("The blip for a heart earned from a Heart Upgrade, copied once per earned heart " +
                 "and placed where this template sits, after the ordinary blips - so the player " +
                 "can see at a glance which hearts are extra. They are the first to be lost. Its " +
                 "sprite and colour are its own: this is where the gold comes from. The template " +
                 "itself stays switched off. Leave it empty and earned hearts look like the rest.")]
        public Image bonusBlipTemplate;

        [Tooltip("Colour of a blip for a heart already lost. Hearts still held keep the colour " +
                 "their template has.")]
        public Color lostTint = new Color(0.35f, 0.18f, 0.28f, 1f);

        [Header("Pace")]
        [Tooltip("The pace sign: the boot, and anything shown with it like the Walk button, " +
                 "under one object. It is switched off while there is no wizard. Leave it empty " +
                 "for no sign.")]
        public GameObject paceSign;

        [Tooltip("A child of the pace sign shown while the wizard runs, which is how they start. " +
                 "Your own art - a boot with speed lines, say.")]
        public GameObject runningLook;

        [Tooltip("A child of the pace sign shown instead while walk mode is on. Your own art - " +
                 "the same boot standing still, say.")]
        public GameObject walkingLook;

        readonly List<HudSlot> slots = new List<HudSlot>();
        readonly List<Image> blips = new List<Image>();
        readonly List<Color> heldColours = new List<Color>();

        PlayerCharacter boundWizard;
        int builtVersion = NotBuilt;
        int builtBonusHearts = NotBuilt;

        void Awake()
        {
            if (slotTemplate != null)
                slotTemplate.gameObject.SetActive(false);

            if (blipTemplate != null)
                blipTemplate.gameObject.SetActive(false);

            if (bonusBlipTemplate != null)
                bonusBlipTemplate.gameObject.SetActive(false);

            if (spellBar == null || slotTemplate == null)
                Debug.LogError("The HUD is missing part of its rig. It wants a spell bar with one " +
                               "HudSlot to copy, which stays switched off.", this);
        }

        void LateUpdate()
        {
            BindToCurrentWizard();

            bool showing = boundWizard != null;

            if (spellBar != null)
                spellBar.gameObject.SetActive(showing);

            ShowKnowledge(showing);
            ShowHealthBar(showing);
            ShowPace(showing);

            if (!showing)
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

        void ShowKnowledge(bool showing)
        {
            if (knowledgeCounter != null)
                knowledgeCounter.SetActive(showing);

            if (showing)
                knowledgeDigits.Show(Progress.Scrap);
        }

        void ShowHealthBar(bool showing)
        {
            if (blipTemplate != null)
                blipTemplate.transform.parent.gameObject.SetActive(showing);
        }

        void ShowPace(bool showing)
        {
            bool isWalking = showing && boundWizard.Logic.Steering.IsWalking;

            Show(paceSign, showing);
            Show(runningLook, showing && !isWalking);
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

            if (blips.Count != health.Max || builtBonusHearts != health.Bonus)
                BuildBlips(health);

            for (int i = 0; i < blips.Count; i++)
                blips[i].color = i < health.Current ? heldColours[i] : lostTint;
        }

        void BuildBlips(PlayerLogic.Health health)
        {
            foreach (Image blip in blips)
                Destroy(blip.gameObject);

            blips.Clear();
            heldColours.Clear();
            builtBonusHearts = health.Bonus;

            AddBlips(blipTemplate, health.Max - health.Bonus);
            AddBlips(bonusBlipTemplate != null ? bonusBlipTemplate : blipTemplate, health.Bonus);
        }

        void AddBlips(Image template, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Image blip = Instantiate(template, template.transform.parent);
                blip.transform.SetSiblingIndex(template.transform.GetSiblingIndex());
                blip.gameObject.SetActive(true);
                blips.Add(blip);
                heldColours.Add(template.color);
            }
        }
    }
}
