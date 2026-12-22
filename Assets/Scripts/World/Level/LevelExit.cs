using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.Player;
using FallingWizard.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    public class LevelExit : Item
    {
        [Header("Ending")]
        [Tooltip("Tick on the last level's exit to show the ending instead of the Level Select.")]
        public bool isFinalExit;

        [Tooltip("Seconds between reaching the exit and the Level Complete screen. Waits for the " +
                 "last book to pop.")]
        [Min(0f)] public float endingSeconds = 1f;

        [Tooltip("A child shown the moment the wizard reaches the exit: fireworks, a flag, your " +
                 "own art. Leave it empty for none.")]
        public GameObject endingLook;

        protected override void OnPlayerEntered(PlayerCharacter wizard)
        {
            if (Ui.IsModalOpen || !wizard.Logic.health.IsAlive)
                return;

            Game.CompleteLevel(SceneManager.GetActiveScene().name);
            Game.HoldTheWizard();
            Ui.ClaimScreen();

            wizard.Logic.IsInvulnerable = true;
            ShowLook(endingLook, true);
            Invoke(nameof(ShowLevelComplete), Mathf.Max(endingSeconds, DeliverTheBooks(wizard)));
        }

        static float DeliverTheBooks(PlayerCharacter wizard) =>
            wizard.Books != null ? wizard.Books.Deliver() : 0f;

        void ShowLevelComplete()
        {
            if (LevelCompleteScreen.Open(SceneManager.GetActiveScene().name, LeaveTheLevel) == null)
                LeaveTheLevel();
        }

        void LeaveTheLevel()
        {
            Ui.ReleaseScreen();

            if (isFinalExit)
                ShowTheEnd();
            else
                Game.LoadLevelSelect();
        }

        static void ShowTheEnd()
        {
            ChoiceScreen screen = ChoiceScreen.Open(Loc.Get(Loc.Keys.EndTitle),
                Loc.Get(Loc.Keys.EndBlurb));

            if (screen == null)
            {
                Game.LoadLevelSelect();
                return;
            }

            screen.Choice(Loc.Get(Loc.Keys.EndLevelSelect), () => screen.CloseThen(Game.LoadLevelSelect))
                  .Choice(Loc.Get(Loc.Keys.EndMainMenu), () => screen.CloseThen(Game.LoadMainMenu));
        }
    }
}
