using FallingWizard.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.Menus
{
    public class PauseMenuController : MenuScreen
    {
        [Header("Buttons")]
        [Tooltip("Closes the pause menu; selected first.")]
        [SerializeField] Button resumeButton;

        [Tooltip("Starts the level over.")]
        [SerializeField] Button restartButton;

        [Tooltip("Opens Settings.")]
        [SerializeField] Button settingsButton;

        [Tooltip("Leaves the level for the main menu.")]
        [SerializeField] Button mainMenuButton;

        [Tooltip("Quits the game.")]
        [SerializeField] Button quitButton;

        protected override Selectable DefaultSelection => resumeButton;

        void Start() => HidePanel();

        protected override void WireButtons()
        {
            resumeButton.onClick.AddListener(Resume);
            restartButton.onClick.AddListener(Game.RestartLevel);
            settingsButton.onClick.AddListener(OpenSettings);
            mainMenuButton.onClick.AddListener(Game.LoadMainMenu);
            quitButton.onClick.AddListener(Game.Quit);
        }

        protected override void OnBackPressed()
        {
            if (Game.IsPaused)
                Resume();
            else
                Pause();
        }

        void Resume()
        {
            HidePanel();
            Game.SetPaused(false);
        }

        void Pause()
        {
            Game.SetPaused(true);
            ShowPanel();
        }
    }
}
