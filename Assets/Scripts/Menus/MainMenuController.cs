using FallingWizard.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.Menus
{
    public class MainMenuController : MenuScreen
    {
        const string TitleState = "Title";
        const string MenuState = "Menu";
        const string SkipTrigger = "Skip";

        [Header("Title Screen")]
        [Tooltip("The Animator that shows the title screen and then brings the menu in. Its " +
                 "'Title' state is the title screen and its 'Menu' state is the menu arriving; " +
                 "how long each lasts and how it moves is in their clips (Assets/Animations/UI). " +
                 "Any button skips the title screen, and it is only shown the first time the " +
                 "menu opens. Leave it empty to open straight on the menu.")]
        [SerializeField] Animator intro;

        [Header("Buttons")]
        [SerializeField] Button playButton;
        [SerializeField] Button levelSelectButton;
        [SerializeField] Button codeButton;
        [SerializeField] Button settingsButton;
        [SerializeField] Button exitButton;

        static bool hasShownTheTitle;

        protected override Selectable DefaultSelection => playButton;

        bool IsTitleUp => intro != null && intro.GetCurrentAnimatorStateInfo(0).IsName(TitleState);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => hasShownTheTitle = false;

        void Start()
        {
            ShowPanel();

            if (hasShownTheTitle && intro != null)
                intro.Play(MenuState);

            hasShownTheTitle = true;
        }

        void LateUpdate()
        {
            if (IsTitleUp && Controls.WasAnyButtonPressed)
                intro.SetTrigger(SkipTrigger);
        }

        protected override void WireButtons()
        {
            playButton.onClick.AddListener(Game.LoadFirstLevel);
            levelSelectButton.onClick.AddListener(Game.LoadLevelSelect);
            codeButton.onClick.AddListener(OpenCodeScreen);
            settingsButton.onClick.AddListener(OpenSettings);
            exitButton.onClick.AddListener(Game.Quit);
        }


        void OpenCodeScreen() => UI.CodeScreen.Open(ComeBackToTheMenu);

        void ComeBackToTheMenu()
        {
            Game.SetPaused(false);
            ShowPanel();
        }
    }
}
