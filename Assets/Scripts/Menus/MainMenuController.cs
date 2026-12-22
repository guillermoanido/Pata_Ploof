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
        [Tooltip("Plays the 'Title' state, then the 'Menu' state; any button skips the title. " +
                 "Empty opens straight on the menu.")]
        [SerializeField] Animator intro;

        [Header("Buttons")]
        [SerializeField] Button playButton;
        [SerializeField] Button levelSelectButton;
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
            settingsButton.onClick.AddListener(OpenSettings);
            exitButton.onClick.AddListener(Game.Quit);
        }
    }
}
