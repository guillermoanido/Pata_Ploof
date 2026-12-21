using FallingWizard.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.Core
{
    public static class Game
    {
        public const string FirstLevelScene = "1-1";
        public const string TutorialScene = "Tutorial";
        public const string LevelSelectScene = "Level Select";

        const string MainMenuScene = "Main Menu";

        static bool isPausedByAScreen;
        static bool isHoldingTheWizard;
        static bool isChangingScene;
        static bool isLeavingTheScene;

        public static bool IsPaused => isPausedByAScreen || isHoldingTheWizard || isChangingScene;

        public static bool IsHoldingTheWizard => isHoldingTheWizard;

        static bool ShouldStartWithTutorial =>
            !GameSettings.HasFinishedTutorial && Application.CanStreamedLevelBeLoaded(TutorialScene);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay()
        {
            isHoldingTheWizard = false;
            isChangingScene = false;
            isLeavingTheScene = false;
            ClearPause();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void FadeInTheFirstScene()
        {
            HoldTheWorld();
            ScreenTransition.Uncover(LetTheWorldGo);
        }

        public static void SetPaused(bool paused)
        {
            if (isPausedByAScreen == paused)
                return;

            ApplyPause(paused);
        }

        public static void HoldTheWizard() => isHoldingTheWizard = true;

        public static void LoadMainMenu() => Load(MainMenuScene);

        public static void LoadFirstLevel() =>
            Load(ShouldStartWithTutorial ? TutorialScene : FirstLevelScene);

        public static void LoadLevelSelect() => Load(LevelSelectScene);

        public static void LoadLevel(string sceneName) => Load(sceneName);

        public static void RestartLevel() => Load(SceneManager.GetActiveScene().name);

        public static void CompleteLevel(string sceneName)
        {
            Progress.CompleteLevel(sceneName);

            if (sceneName == TutorialScene)
                GameSettings.FinishTutorial();
        }

        public static void Quit()
        {
            GameSettings.Save();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        static void HoldTheWorld()
        {
            isChangingScene = true;
            RunOrStopTheClock();
        }

        static void LetTheWorldGo()
        {
            isChangingScene = false;
            RunOrStopTheClock();
        }

        static void RunOrStopTheClock() =>
            Time.timeScale = isPausedByAScreen || isChangingScene ? 0f : 1f;

        static void Load(string sceneName)
        {
            if (isLeavingTheScene)
                return;

            isLeavingTheScene = true;
            ClearPause();
            HoldTheWorld();
            Ui.ClaimScreen();
            ScreenTransition.Cover(() => Swap(sceneName), LetTheWorldGo);
        }

        static void Swap(string sceneName)
        {
            isLeavingTheScene = false;
            isHoldingTheWizard = false;
            Ui.ReleaseScreen();
            SceneManager.LoadScene(sceneName);
        }

        static void ClearPause() => ApplyPause(false);

        static void ApplyPause(bool paused)
        {
            isPausedByAScreen = paused;
            AudioListener.pause = paused;
            RunOrStopTheClock();
        }
    }
}
