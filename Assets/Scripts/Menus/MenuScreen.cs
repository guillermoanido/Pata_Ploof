using FallingWizard.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.Menus
{
    public abstract class MenuScreen : MonoBehaviour
    {
        [Header("Panels")]
        [Tooltip("The page with this menu's buttons.")]
        [SerializeField] GameObject panel;

        [Tooltip("The Settings page this menu opens.")]
        [SerializeField] SettingsPanel settingsPanel;

        protected abstract Selectable DefaultSelection { get; }

        bool IsSettingsOpen => settingsPanel.gameObject.activeSelf;

        bool IsShowing => panel.activeSelf || IsSettingsOpen;

        void Awake()
        {
            settingsPanel.Closed += CloseSettings;
            WireButtons();
        }

        void Update()
        {
            if (UI.Ui.IsModalOpen)
                return;

            if (Controls.WasPausePressed || (IsShowing && Controls.WasCancelPressed))
                GoBack();
        }

        void OnDestroy() => settingsPanel.Closed -= CloseSettings;

        protected abstract void WireButtons();

        protected virtual void OnBackPressed()
        {
        }

        protected void ShowPanel()
        {
            settingsPanel.gameObject.SetActive(false);
            panel.SetActive(true);
            FocusDefaultSelection();
        }

        protected void HidePanel()
        {
            settingsPanel.gameObject.SetActive(false);
            panel.SetActive(false);
        }

        protected void OpenSettings()
        {
            panel.SetActive(false);
            settingsPanel.gameObject.SetActive(true);
        }

        void CloseSettings() => ShowPanel();

        void GoBack()
        {
            if (IsSettingsOpen)
                CloseSettings();
            else
                OnBackPressed();
        }

        void FocusDefaultSelection()
        {
            if (DefaultSelection != null)
                Controls.Focus(DefaultSelection.gameObject);
        }
    }
}
