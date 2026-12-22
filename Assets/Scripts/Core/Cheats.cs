using System;
using FallingWizard.Player;
using FallingWizard.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FallingWizard.Core
{
    [DefaultExecutionOrder(RunBeforeEverythingElse)]
    public class Cheats : MonoBehaviour
    {
        const int RunBeforeEverythingElse = -200;

        const int LabelFontSize = 18;
        const float LabelWidth = 300f;
        const float LabelHeight = 30f;
        const float LabelTopMargin = 8f;
        const float LabelRightMargin = 20f;
        const string LabelText = "CHEATS ON (M)  LEVELS (L)";

        static readonly Color LabelColour = new Color(1f, 0.82f, 0.25f);

        static Cheats instance;

        public static event Action Toggled;

        public static bool IsActive { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (instance != null)
                return;

            var cheatsObject = new GameObject("Cheats") { hideFlags = HideFlags.HideAndDontSave };
            instance = cheatsObject.AddComponent<Cheats>();
            DontDestroyOnLoad(cheatsObject);
        }

        void Update()
        {
            Keyboard keyboard = Keyboard.current;

            if (keyboard != null && keyboard.mKey.wasPressedThisFrame)
                Toggle();

            if (!IsActive)
                return;

            SetWizardInvulnerable(true);

            if (keyboard != null && keyboard.lKey.wasPressedThisFrame && !Ui.IsModalOpen)
                Game.LoadLevelSelect();
        }

        void OnGUI()
        {
            if (!IsActive)
                return;

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = LabelFontSize,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.UpperRight,
            };

            style.normal.textColor = LabelColour;

            var area = new Rect(Screen.width - (LabelWidth + LabelRightMargin), LabelTopMargin,
                                LabelWidth, LabelHeight);

            GUI.Label(area, LabelText, style);
        }

        void Toggle()
        {
            IsActive = !IsActive;
            Progress.IsSpendingFree = IsActive;

            SetWizardInvulnerable(IsActive);

            Debug.Log(IsActive
                ? "Cheats on: no damage, endless charges, free upgrades, every level open. L: Level Select."
                : "Cheats off.");

            Toggled?.Invoke();
        }

        static void SetWizardInvulnerable(bool invulnerable)
        {
            PlayerCharacter wizard = PlayerCharacter.Instance;

            if (wizard != null)
                wizard.Logic.IsInvulnerable = invulnerable;
        }
    }
}
