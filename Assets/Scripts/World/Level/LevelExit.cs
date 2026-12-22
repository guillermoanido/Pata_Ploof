using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.Player;
using FallingWizard.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    public class LevelExit : Item
    {
        [Header("Ending")]
        [Tooltip("Tick on the last level's exit to show the ending instead of the Level Select.")]
        [SerializeField] bool isFinalExit;

        [Tooltip("Seconds between reaching the exit and the Level Complete screen, at least " +
                 "until the last book pops.")]
        [Min(0f)] [SerializeField] float endingSeconds = 1f;

        [Tooltip("Child shown the moment the wizard reaches the exit, like fireworks or a flag; " +
                 "empty for none.")]
        [SerializeField] GameObject endingLook;

        [Header("Events")]
        [Tooltip("Runs the moment the wizard reaches the exit, for a fanfare.")]
        [SerializeField] UnityEvent onReached = new UnityEvent();

        protected override void OnPlayerEntered(PlayerCharacter wizard)
        {
            if (Ui.IsModalOpen || !wizard.Logic.health.IsAlive)
                return;

            Game.CompleteLevel(SceneManager.GetActiveScene().name);
            Game.HoldTheWizard();
            Ui.ClaimScreen();

            wizard.Logic.IsInvulnerable = true;
            Looks.Show(endingLook, true);
            onReached.Invoke();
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
