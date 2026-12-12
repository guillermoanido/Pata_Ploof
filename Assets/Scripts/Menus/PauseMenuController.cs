using FallingWizard.Core;
using FallingWizard.Player;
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
            restartButton.onClick.AddListener(RestartLevel);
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

        protected override void OnRestartPressed() => RestartLevel();

        static void RestartLevel()
        {
            PlayerCharacter wizard = PlayerCharacter.Instance;

            if (wizard == null || wizard.Logic.health.IsAlive)
                Game.RestartLevel();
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
