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
        [Tooltip("Tick this on the exit of the last level there is. Instead of going back to the " +
                 "Level Select, it shows the screen saying the wizard made it down the tower. " +
                 "When more levels are built, untick it here and tick it on the new last exit.")]
        public bool isFinalExit;

        [Tooltip("Seconds between the wizard reaching the exit and the Level Complete screen " +
                 "coming up. The level keeps running for this long with the wizard's controls " +
                 "taken away and the wizard stopped where they touched the exit, in the air or " +
                 "not, and nothing can hurt them.")]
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

            wizard.Logic.Invulnerable = true;
            ShowLook(endingLook, true);
            Invoke(nameof(ShowLevelComplete), endingSeconds);
        }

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
