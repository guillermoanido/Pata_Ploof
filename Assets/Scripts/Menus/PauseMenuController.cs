using FallingWizard.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.Menus
{
    public class PauseMenuController : MenuScreen
    {
        [Header("Buttons")]
        [SerializeField] Button resumeButton;
        [SerializeField] Button restartButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button mainMenuButton;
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
