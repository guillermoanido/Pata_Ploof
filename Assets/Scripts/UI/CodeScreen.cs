using System;
using FallingWizard.Core;
using FallingWizard.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class CodeScreen : MonoBehaviour
    {
        const string PrefabName = "Code Screen";

        const char Blank = ' ';

        [Header("Rig")]
        [Tooltip("The boxes the letters go in, left to right. One per letter of a code.")]
        public Box[] boxes = new Box[0];

        [Tooltip("The row holding the boxes. It is what the cursor rests on while this screen is " +
                 "open, so the arrows and the confirm button never reach the menu behind it.")]
        public Selectable boxRow;

        [Tooltip("Where the game says a code is wrong. Empty until then.")]
        public TextMeshProUGUI status;

        [Tooltip("Tries the code. Enter and the controller's confirm button do the same.")]
        public Button confirmButton;

        [Tooltip("Goes back to where this was opened from. Escape and the controller's back " +
                 "button do the same.")]
        public Button cancelButton;

        [Header("Holding a Direction")]
        [Tooltip("Seconds a direction is held before it starts repeating.")]
        [Min(0f)] public float secondsBeforeRepeat = 0.4f;

        [Tooltip("Seconds between one repeat and the next. Lower runs through the letters faster.")]
        [Min(0f)] public float secondsBetweenRepeats = 0.12f;

        static CodeScreen openScreen;

        char[] letters;
        int cursor;

        Vector2Int heldStep;
        float nextStepAt;

        int openedOnFrame;

        Keyboard keyboard;
        Action onCancel;

        public static bool IsOpen => openScreen != null;

        void Awake()
        {
            letters = new string(Blank, boxes.Length).ToCharArray();

            confirmButton.onClick.AddListener(Confirm);
            cancelButton.onClick.AddListener(Cancel);
        }

        void OnEnable()
        {
            keyboard = Keyboard.current;

            if (keyboard != null)
                keyboard.onTextInput += TypeLetter;
        }

        void Update()
        {
            if (Time.frameCount == openedOnFrame)
                return;

            if (Core.Controls.WasPausePressed || Core.Controls.WasCancelPressed)
                Cancel();
            else if (Core.Controls.WasSubmitPressed)
                Confirm();
            else if (keyboard != null && keyboard.backspaceKey.wasPressedThisFrame)
                Erase();
            else
                FollowTheArrows();
        }

        void OnDisable()
        {
            if (keyboard != null)
                keyboard.onTextInput -= TypeLetter;
        }

        void OnDestroy()
        {
            if (openScreen == this)
                MarkClosed();
        }

        public static CodeScreen Open(Action onCancel)
        {
            if (openScreen != null)
                return openScreen;

            openScreen = Ui.OpenScreen<CodeScreen>(PrefabName);

            if (openScreen == null)
            {
                onCancel();
                return null;
            }

            Ui.ClaimScreen();
            openScreen.onCancel = onCancel;
            openScreen.openedOnFrame = Time.frameCount;
            openScreen.ShowStatus(string.Empty);
            openScreen.ShowLetters();
            Core.Controls.Focus(openScreen.boxRow.gameObject);

            return openScreen;
        }

        void TypeLetter(char typed)
        {
            char letter = char.ToUpperInvariant(typed);

            if (Checkpoints.Letters.IndexOf(letter) < 0)
                return;

            Write(letter);
            MoveCursor(1);
        }

        void Write(char letter)
        {
            letters[cursor] = letter;
            ShowStatus(string.Empty);
            ShowLetters();
        }

        void MoveCursor(int step)
        {
            cursor = Mathf.Clamp(cursor + step, 0, letters.Length - 1);
            ShowLetters();
        }

        void Erase()
        {
            if (letters[cursor] == Blank)
                MoveCursor(-1);

            Write(Blank);
        }

        void FollowTheArrows()
        {
            Vector2Int step = Core.Controls.ReadMenuStep();
            bool isHeld = step == heldStep;

            if (step == Vector2Int.zero || (isHeld && Time.unscaledTime < nextStepAt))
            {
                heldStep = step;
                return;
            }

            heldStep = step;
            nextStepAt = Time.unscaledTime + (isHeld ? secondsBetweenRepeats : secondsBeforeRepeat);

            if (step.y != 0)
                Write(LetterAfter(letters[cursor], step.y));
            else
                MoveCursor(step.x);
        }

        static char LetterAfter(char letter, int step)
        {
            int count = Checkpoints.Letters.Length;
            int index = Checkpoints.Letters.IndexOf(letter);

            if (index < 0)
                return Checkpoints.Letters[step > 0 ? 0 : count - 1];

            return Checkpoints.Letters[(index + step + count) % count];
        }

        void Confirm()
        {
            if (!Checkpoints.TryFind(new string(letters), out Checkpoints.Checkpoint found))
            {
                cursor = 0;
                ShowLetters();
                ShowStatus(Loc.Get(Loc.Keys.CodeWrong));
                return;
            }

            Close();

            if (Progress.HasAnythingToLose)
                AskBeforeResuming(found);
            else
                Resume(found);
        }

        void AskBeforeResuming(Checkpoints.Checkpoint found)
        {
            ChoiceScreen screen = ChoiceScreen.Open(Loc.Get(Loc.Keys.CodeReplaceTitle),
                Loc.Get(Loc.Keys.CodeReplaceBlurb));

            if (screen == null)
            {
                onCancel();
                return;
            }

            screen.Choice(Loc.Get(Loc.Keys.CodeReplaceCancel), () => screen.CloseThen(onCancel))
                  .Choice(Loc.Get(Loc.Keys.CodeReplaceConfirm), () => screen.CloseThen(() => Resume(found)));
        }

        static void Resume(Checkpoints.Checkpoint found)
        {
            Progress.Restore(found.progress);

            if (SkillScreen.Open(() => Game.LoadLevel(found.level)) == null)
                Game.LoadLevel(found.level);
        }

        void Cancel()
        {
            Close();
            onCancel();
        }

        void ShowLetters()
        {
            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].letter.text = letters[i].ToString();
                boxes[i].cursorLook.SetActive(i == cursor);
            }
        }

        void ShowStatus(string text)
        {
            if (status != null)
                status.text = text;
        }

        void Close()
        {
            MarkClosed();
            Destroy(gameObject);
        }

        static void MarkClosed()
        {
            openScreen = null;
            Ui.ReleaseScreen();
        }

        [Serializable]
        public class Box
        {
            public TextMeshProUGUI letter;

            [Tooltip("Shown on the box the next letter goes in, hidden on the others.")]
            public GameObject cursorLook;
        }
    }
}
