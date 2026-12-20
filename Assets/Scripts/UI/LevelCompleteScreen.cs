using System;
using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.Menus;
using FallingWizard.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class LevelCompleteScreen : MonoBehaviour
    {
        const string PrefabName = "Level Complete";

        const float LastFrame = 1f;

        [Tooltip("The Animator that brings the screen in: the banner, then the panel and its rows, " +
                 "then the Continue button. Every timing is in its clip (Assets/Animations/UI). " +
                 "Pressing the confirm button early jumps to the end of it.")]
        public Animator reveal;

        [Tooltip("The panel saying what was found in the level, out of what there is. It is the " +
                 "same kind of panel as on the Level Select, so give its rows your own icons the " +
                 "same way. In a level with nothing to find, its title is hidden too.")]
        public LevelFindings tally;

        [Tooltip("The button that leaves the screen. The reveal keeps it from being pressed, " +
                 "through the Interactable tick of its Canvas Group, until everything else has " +
                 "been shown.")]
        public Button continueButton;

        [Tooltip("Seconds the finished screen waits for the button before it carries on by " +
                 "itself. 0 waits for as long as it takes.")]
        [Min(0f)] public float closeAfterSeconds = 12f;

        Action whenClosed;
        float waitedForTheButton;
        bool isClosed;

        bool IsRevealOver => continueButton.IsInteractable();

        void Update()
        {
            if (!IsRevealOver)
                SkipTheRevealIfAsked();
            else
                WaitForTheButton(Time.unscaledDeltaTime);
        }

        public static LevelCompleteScreen Open(string sceneName, Action whenClosed)
        {
            var screen = Ui.OpenScreen<LevelCompleteScreen>(PrefabName);

            if (screen == null)
                return null;

            Game.SetPaused(true);
            screen.Show(FindWhatIsIn(sceneName), whenClosed);

            return screen;
        }

        static LevelCatalogue.Level FindWhatIsIn(string sceneName)
        {
            var catalogue = Resources.Load<LevelCatalogue>(LevelCatalogue.ResourcePath);
            return catalogue != null ? catalogue.Find(sceneName) : null;
        }

        void Show(LevelCatalogue.Level level, Action next)
        {
            whenClosed = next;
            continueButton.onClick.AddListener(Close);

            tally.Show(Loc.Get(Loc.Keys.CompleteFound), level, true);
            tally.title.gameObject.SetActive(level != null && level.things.Count > 0);
        }

        void SkipTheRevealIfAsked()
        {
            if (Controls.WasSubmitPressed)
                reveal.Play(reveal.GetCurrentAnimatorStateInfo(0).fullPathHash, 0, LastFrame);
        }

        void WaitForTheButton(float deltaTime)
        {
            if (waitedForTheButton == 0f && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(continueButton.gameObject);

            waitedForTheButton += deltaTime;

            if (closeAfterSeconds > 0f && waitedForTheButton >= closeAfterSeconds)
                Close();
        }

        void Close()
        {
            if (isClosed)
                return;

            isClosed = true;
            Destroy(gameObject);
            whenClosed?.Invoke();
        }
    }
}
