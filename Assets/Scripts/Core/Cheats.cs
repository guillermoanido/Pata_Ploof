using System;
using FallingWizard.Player;
using FallingWizard.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FallingWizard.Core
{
    [DefaultExecutionOrder(RunBeforeEverythingElse)]
    public class Cheats : MonoBehaviour
    {
        const int RunBeforeEverythingElse = -200;
        const string PrefabName = "Cheats";
        const string LabelFormat = "CHEATS ON ({0})  LEVELS ({1})";

        [Header("Keys")]
        [Tooltip("Key that turns cheats on and off while playing.")]
        [SerializeField] Key toggleKey = Key.M;

        [Tooltip("Key that opens the Level Select while cheats are on.")]
        [SerializeField] Key levelSelectKey = Key.L;

        [Header("Look")]
        [Tooltip("Label shown only while cheats are on; the game writes the two keys into it.")]
        [SerializeField] TMP_Text onLabel;

        static Cheats instance;

        public static event Action Toggled;

        public static bool IsActive { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install()
        {
            if (instance != null)
                return;

            var prefab = Resources.Load<Cheats>(PrefabName);

            if (prefab == null)
            {
                Debug.LogWarning($"No '{PrefabName}' prefab in a Resources folder, so there are no cheats.");
                return;
            }

            instance = Instantiate(prefab);
            DontDestroyOnLoad(instance.gameObject);
        }

        void Awake() => ShowLabel();

        void Update()
        {
            if (WasPressed(toggleKey))
                Toggle();

            if (!IsActive)
                return;

            SetWizardInvulnerable(true);

            if (WasPressed(levelSelectKey) && !Ui.IsModalOpen)
                Game.LoadLevelSelect();
        }

        void ShowLabel()
        {
            if (onLabel == null)
                return;

            onLabel.text = string.Format(LabelFormat, toggleKey, levelSelectKey);
            onLabel.gameObject.SetActive(IsActive);
        }

        static bool WasPressed(Key key)
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && key != Key.None && keyboard[key].wasPressedThisFrame;
        }

        void Toggle()
        {
            IsActive = !IsActive;
            Progress.IsSpendingFree = IsActive;

            SetWizardInvulnerable(IsActive);
            ShowLabel();

            Debug.Log(IsActive
                ? $"Cheats on: no damage, endless charges, free upgrades, every level open. {levelSelectKey}: Level Select."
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
