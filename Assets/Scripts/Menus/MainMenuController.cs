using FallingWizard.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.Menus
{
    public class MainMenuController : MenuScreen
    {
        [Header("Buttons")]
        [SerializeField] Button playButton;
        [SerializeField] Button levelSelectButton;
        [SerializeField] Button codeButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button exitButton;

        protected override Selectable DefaultSelection => playButton;

        void Start() => ShowPanel();

        protected override void WireButtons()
        {
            playButton.onClick.AddListener(OpenSkillScreen);
            levelSelectButton.onClick.AddListener(Game.LoadLevelSelect);
            codeButton.onClick.AddListener(OpenCodeScreen);
            settingsButton.onClick.AddListener(OpenSettings);
            exitButton.onClick.AddListener(Game.Quit);
        }

        static void OpenSkillScreen() => UI.SkillScreen.Open(Game.LoadFirstLevel);

        void OpenCodeScreen() => UI.CodeScreen.Open(ComeBackToTheMenu);

        void ComeBackToTheMenu()
        {
            Game.SetPaused(false);
            ShowPanel();
        }
    }
}
