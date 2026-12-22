using System;
using FallingWizard.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class ControlsScreen : MonoBehaviour
    {
        const string PrefabName = "Controls Screen";

        [Tooltip("One entry per line of the sheet: the action, its name and its two buttons.")]
        [SerializeField] Row[] rows = new Row[0];

        [Header("Rig")]
        [Tooltip("Closes the sheet; selected first.")]
        [SerializeField] Button closeButton;

        static ControlsScreen openScreen;

        void Awake()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(Close);
        }

        void OnEnable()
        {
            Loc.Changed += ShowRows;
            ShowRows();
        }

        void Update()
        {
            if (Core.Controls.WasPausePressed || Core.Controls.WasCancelPressed)
                Close();
        }

        void OnDisable() => Loc.Changed -= ShowRows;

        void OnDestroy()
        {
            if (openScreen == this)
                MarkClosed();
        }

        public static ControlsScreen Open()
        {
            if (openScreen != null)
                return openScreen;

            openScreen = Ui.OpenScreen<ControlsScreen>(PrefabName);

            if (openScreen == null)
                return null;

            Ui.ClaimScreen();

            if (openScreen.closeButton != null)
                Core.Controls.Focus(openScreen.closeButton.gameObject);

            return openScreen;
        }

        void ShowRows()
        {
            foreach (Row row in rows)
                row.Show();
        }

        void Close()
        {
            MarkClosed();
            Destroy(gameObject);
        }

        void MarkClosed()
        {
            openScreen = null;
            Ui.ReleaseScreen();
        }

        [Serializable]
        public class Row
        {
            [Tooltip("Translation key of the row's name, for example 'controls.move'.")]
            [SerializeField] string nameKey;

            [Tooltip("The number put in a name with {0} in it, like 'controls.spell'; 0 for none.")]
            [Min(0)] [SerializeField] int number;

            [Tooltip("The input action this row explains, for example 'Player/Move'.")]
            [SerializeField] string action;

            [Tooltip("Where the row's name is written.")]
            [SerializeField] TextMeshProUGUI nameLabel;

            [Tooltip("The keyboard's button for this row; its Device is Keyboard.")]
            [SerializeField] ButtonPrompt keyboardPrompt;

            [Tooltip("The controller's button for this row; its Device is Controller.")]
            [SerializeField] ButtonPrompt controllerPrompt;

            public void Show()
            {
                InputAction input = Core.Controls.Lookup(action);

                if (nameLabel != null)
                    nameLabel.text = number > 0 ? Loc.Format(nameKey, number) : Loc.Get(nameKey);

                if (keyboardPrompt != null)
                    keyboardPrompt.Show(input);

                if (controllerPrompt != null)
                    controllerPrompt.Show(input);
            }
        }
    }
}
