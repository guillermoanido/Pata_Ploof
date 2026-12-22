using System;
using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class SkillScreen : MonoBehaviour
    {
        const string PrefabName = "Skill Screen";

        const int OneColumn = 1;

        [Header("Words")]
        [Tooltip("How much Knowledge the player has.")]
        [SerializeField] TextMeshProUGUI purse;

        [Tooltip("Tells the player what to do with the spell under the cursor.")]
        [SerializeField] TextMeshProUGUI hint;

        [Tooltip("Shown only when the spell catalogue cannot be found.")]
        [SerializeField] GameObject noBookNotice;

        [Header("Buttons")]
        [Tooltip("Closes the screen and goes on to the level.")]
        [SerializeField] Button diveButton;

        readonly List<SpellSlot> slots = new List<SpellSlot>();
        readonly List<SpellCard> cards = new List<SpellCard>();

        AbilityBook book;
        Action onDive;
        Action onClose;
        string diveKey = Loc.Keys.SkillDive;
        string focusKey = string.Empty;
        InputAction[] slotInputs;
        int openedOnFrame;

        void Awake()
        {
            if (diveButton != null)
                diveButton.onClick.AddListener(Leave);
        }

        void Update()
        {
            if (ShouldLeave())
            {
                Leave();
                return;
            }

            FollowTheCursor();
            AssignToPressedSlot();
        }

        void OnDestroy()
        {
            Core.Controls.SchemeChanged -= Refresh;
            Loc.Changed -= Refresh;
        }

        public static SkillScreen Open(Action onDive, string labelKey = null) =>
            CreateScreen(onDive, labelKey, null);

        public static SkillScreen OpenInLevel(Action onClose) =>
            CreateScreen(null, Loc.Keys.SkillBack, onClose);

        static SkillScreen CreateScreen(Action onDive, string labelKey, Action onClose)
        {
            var screen = Ui.OpenScreen<SkillScreen>(PrefabName);

            if (screen == null)
                return null;

            Game.SetPaused(true);
            Ui.ClaimScreen();

            screen.onDive = onDive;
            screen.diveKey = string.IsNullOrEmpty(labelKey) ? Loc.Keys.SkillDive : labelKey;
            screen.onClose = onClose;
            screen.openedOnFrame = Time.frameCount;
            screen.book = Resources.Load<AbilityBook>(AbilityBook.ResourcePath);
            screen.Build();

            return screen;
        }

        void Build()
        {
            slotInputs = new InputAction[PlayerLogic.Spellbook.SlotCount];

            for (int i = 0; i < slotInputs.Length; i++)
                slotInputs[i] = FindSlotAction(i);

            if (book != null)
                PlayerLogic.Spellbook.Seed(book);

            FindSlots();
            FindCards();
            WireTheCursor();
            WarnAboutSpellsWithoutCards();

            Core.Controls.SchemeChanged += Refresh;
            Loc.Changed += Refresh;

            Refresh();
            FocusCard();
        }

        void FindSlots()
        {
            GetComponentsInChildren(true, slots);

            while (slots.Count > PlayerLogic.Spellbook.SlotCount)
            {
                slots[slots.Count - 1].gameObject.SetActive(false);
                slots.RemoveAt(slots.Count - 1);
            }

            for (int i = 0; i < slots.Count; i++)
            {
                int index = i;
                slots[i].Plate.onClick.AddListener(() => Assign(FindFocusedSpell(), index));
            }
        }

        void FindCards()
        {
            GetComponentsInChildren(true, cards);
            cards.RemoveAll(HideIfItHasNoSpell);

            foreach (SpellCard card in cards)
            {
                Ability spell = card.Spell;
                card.PickButton.onClick.AddListener(() => Focus(spell));
                card.ActionButton.onClick.AddListener(() => Act(spell));
            }
        }

        static bool HideIfItHasNoSpell(SpellCard card)
        {
            if (card.HasSpell)
                return false;

            card.gameObject.SetActive(false);
            return true;
        }

        void WireTheCursor()
        {
            int columns = CountColumns();

            for (int i = 0; i < cards.Count; i++)
            {
                LeaveOffTheCursor(cards[i].PickButton);
                cards[i].ActionButton.navigation = WireStop(i, columns);
            }

            foreach (SpellSlot slot in slots)
                LeaveOffTheCursor(slot.Plate);

            if (diveButton != null)
                diveButton.navigation = new Navigation
                {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = ActionAt(FirstOfLastRow(columns)),
                };
        }

        int CountColumns()
        {
            GridLayoutGroup grid = cards.Count > 0 ? cards[0].GetComponentInParent<GridLayoutGroup>() : null;
            bool isFixed = grid != null && grid.constraint == GridLayoutGroup.Constraint.FixedColumnCount;

            return isFixed ? Mathf.Max(OneColumn, grid.constraintCount) : OneColumn;
        }

        static void LeaveOffTheCursor(Selectable selectable)
        {
            if (selectable != null)
                selectable.navigation = new Navigation { mode = Navigation.Mode.None };
        }

        Navigation WireStop(int index, int columns)
        {
            int column = index % columns;

            return new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnLeft = column > 0 ? ActionAt(index - 1) : null,
                selectOnRight = column < columns - 1 ? ActionAt(index + 1) : null,
                selectOnUp = ActionAt(index - columns),
                selectOnDown = FindStopBelow(index, columns),
            };
        }

        Selectable ActionAt(int index) =>
            index >= 0 && index < cards.Count ? cards[index].ActionButton : null;

        Selectable FindStopBelow(int index, int columns)
        {
            if (index + columns < cards.Count)
                return ActionAt(index + columns);

            return index < FirstOfLastRow(columns) ? ActionAt(cards.Count - 1) : diveButton;
        }

        int FirstOfLastRow(int columns) => (cards.Count - 1) / columns * columns;

        void WarnAboutSpellsWithoutCards()
        {
            if (book == null)
                return;

            foreach (Ability spell in book.Spells)
            {
                if (spell != null && CardFor(spell) == null)
                    Debug.LogWarning($"{spell.Name} has no card on the Skill Screen.", this);
            }
        }

        SpellCard CardFor(Ability spell) => cards.Find(card => card.Spell == spell);

        void Refresh()
        {
            purse.text = Loc.Format(Loc.Keys.SkillPurse, Progress.Scrap);
            hint.text = WriteHint();
            Ui.Retext(diveButton, Loc.Get(diveKey));

            if (noBookNotice != null)
                noBookNotice.SetActive(book == null);

            for (int i = 0; i < slots.Count; i++)
                ShowSlot(slots[i], i);

            foreach (SpellCard card in cards)
                ShowCard(card);
        }

        string WriteHint()
        {
            Ability picked = FindSpell(focusKey);

            if (picked == null)
                return Loc.Get(Loc.Keys.SkillHintPick);

            string spellName = NameOf(picked);

            return Progress.Owns(picked.Key)
                ? Loc.Format(Loc.Keys.SkillHintMove, spellName)
                : Loc.Format(Loc.Keys.SkillHintLocked, spellName);
        }

        Ability FindSpell(string key) => book != null ? book.Find(key) : null;

        string NameOf(Ability spell)
        {
            SpellCard card = CardFor(spell);
            return card != null ? card.SpellName : spell.Name;
        }

        void ShowSlot(SpellSlot slot, int index)
        {
            Ability held = FindSpellInSlot(index);

            slot.Show(held, held != null ? CardFor(held) : null, FindSlotAction(index));
        }

        Ability FindSpellInSlot(int slot) =>
            book != null ? book.Find(Progress.EquippedIn(slot)) : null;

        void ShowCard(SpellCard card)
        {
            int slot = Progress.SlotHolding(card.Spell.Key);

            card.Show(slot >= 0, FindSlotAction(slot));
        }

        void FocusCard()
        {
            SpellCard toFocus = null;

            foreach (SpellCard card in cards)
            {
                if (toFocus == null || card.Spell.Key == focusKey)
                    toFocus = card;
            }

            if (toFocus != null)
                Core.Controls.Focus(toFocus.ActionButton.gameObject);
        }

        bool ShouldLeave() =>
            Time.frameCount != openedOnFrame &&
            (Core.Controls.WasPausePressed || Core.Controls.WasCancelPressed ||
             Core.Controls.WasLoadoutPressed);

        void Leave()
        {
            Ui.ReleaseScreen();

            Destroy(gameObject);

            onDive?.Invoke();
            onClose?.Invoke();
        }

        void FollowTheCursor()
        {
            SpellCard card = CardUnderCursor();

            if (card == null || card.Spell.Key == focusKey)
                return;

            focusKey = card.Spell.Key;
            hint.text = WriteHint();
        }

        SpellCard CardUnderCursor()
        {
            GameObject selected = EventSystem.current != null
                ? EventSystem.current.currentSelectedGameObject
                : null;

            return cards.Find(card => card.IsSelected(selected));
        }

        void AssignToPressedSlot()
        {
            Ability picked = FindFocusedSpell();

            if (picked == null || slotInputs == null)
                return;

            for (int i = 0; i < slotInputs.Length; i++)
            {
                if (slotInputs[i] != null && slotInputs[i].WasPressedThisFrame())
                {
                    Assign(picked, i);
                    return;
                }
            }
        }

        Ability FindFocusedSpell()
        {
            SpellCard card = CardUnderCursor();

            if (card != null)
                focusKey = card.Spell.Key;

            return FindSpell(focusKey);
        }

        void Assign(Ability spell, int slot)
        {
            if (spell == null || !Progress.Owns(spell.Key) || spell.IsLocked)
                return;

            Ability held = FindSpellInSlot(slot);

            if (held != null && held.IsLocked)
                return;

            PlayerCharacter wizard = PlayerCharacter.Instance;

            if (wizard != null)
                wizard.Logic.spellbook.TryEquip(spell, slot);
            else
                Progress.Place(slot, spell.Key);

            ApplyChanges(spell);
        }

        void ApplyChanges(Ability changed)
        {
            focusKey = changed.Key;

            PlayerCharacter wizard = PlayerCharacter.Instance;

            if (wizard != null)
                wizard.Logic.spellbook.Reload();

            Refresh();
            FocusCard();
        }

        void Focus(Ability spell)
        {
            focusKey = spell.Key;
            Refresh();
        }

        void Act(Ability spell)
        {
            if (!Progress.Owns(spell.Key))
            {
                LearnWithCheats(spell);
                return;
            }

            Ability.Upgrade nextUpgrade = spell.NextUpgrade(Progress.Rank(spell.Key));

            if (nextUpgrade != null && Progress.TryUpgrade(spell.Key, nextUpgrade.Cost, spell.MaxRank))
                ApplyChanges(spell);
        }

        void LearnWithCheats(Ability spell)
        {
            if (!Progress.IsSpendingFree)
                return;

            Progress.Grant(spell.Key);

            int freeSlot = Progress.FirstEmptySlot();

            if (freeSlot >= 0 && !spell.IsLocked)
                Progress.Equip(freeSlot, spell.Key);

            ApplyChanges(spell);
        }

        static InputAction FindSlotAction(int slot)
        {
            if (slot < 0 || slot >= PlayerLogic.Spellbook.SlotActions.Count)
                return null;

            return Core.Controls.Player(PlayerLogic.Spellbook.SlotActions[slot]);
        }

        class Door : MonoBehaviour
        {
            const string ObjectName = "Loadout Door";

            static Door instance;

            SkillScreen openScreen;
            bool wasPaused;

            [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
            static void Install()
            {
                if (instance != null)
                    return;

                var doorObject = new GameObject(ObjectName, typeof(Door));
                DontDestroyOnLoad(doorObject);
                instance = doorObject.GetComponent<Door>();
            }

            void Update()
            {
                if (!Cheats.IsActive || openScreen != null || Ui.IsModalOpen ||
                    !Core.Controls.WasLoadoutPressed)
                    return;

                wasPaused = Game.IsPaused;
                openScreen = OpenInLevel(OnScreenClosed);
            }

            void OnScreenClosed()
            {
                openScreen = null;

                if (!wasPaused)
                    Game.SetPaused(false);
            }
        }
    }
}
