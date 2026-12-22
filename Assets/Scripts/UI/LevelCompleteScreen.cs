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

        [Tooltip("Seconds the finished screen waits before carrying on by itself; 0 waits forever.")]
        [Min(0f)] [SerializeField] float closeAfterSeconds;

        [Header("Rig")]
        [Tooltip("Plays the reveal, whose clip holds every timing; confirm skips to its end.")]
        [SerializeField] Animator reveal;

        [Tooltip("The panel that lists what was found in the level.")]
        [SerializeField] LevelFindings tally;

        [Tooltip("Leaves the screen; the reveal keeps it disabled until everything is shown.")]
        [SerializeField] Button continueButton;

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
            tally.ShowTitle(level != null && level.things.Count > 0);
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
