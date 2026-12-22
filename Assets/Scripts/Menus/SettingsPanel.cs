using System;
using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.Menus
{
    public class SettingsPanel : MonoBehaviour
    {
        const float AsPercent = 100f;

        const float TextSizeStep = 0.05f;

        static readonly Language[] Languages = (Language[])Enum.GetValues(typeof(Language));

        [SerializeField] TMP_Dropdown resolutionDropdown;
        [SerializeField] Toggle fullscreenToggle;
        [SerializeField] Slider volumeSlider;
        [SerializeField] TMP_Text volumeValueLabel;
        [SerializeField] Button backButton;

        [Tooltip("Wipes every spell, all the Knowledge and every heart and returns to the " +
                 "main menu, after asking.")]
        [SerializeField] Button resetSaveButton;

        [Tooltip("Opens a read-only sheet of every button, keyboard down one column and " +
                 "controller down the other.")]
        [SerializeField] Button controlsButton;

        [Tooltip("The language row's dropdown. Empty hides the row.")]
        [SerializeField] TMP_Dropdown languageDropdown;

        [Tooltip("The Pixel Font row's toggle. Empty hides the row.")]
        [SerializeField] Toggle pixelFontToggle;

        [Tooltip("The Text Size row's slider; 1 is the built size. Set Min 1 and Max at most 2 " +
                 "on the Slider. Empty hides the row.")]
        [SerializeField] Slider textSizeSlider;

        [Tooltip("Shows the Text Size slider's value as a percentage.")]
        [SerializeField] TMP_Text textSizeValueLabel;

        [Tooltip("Rows hidden on consoles. Keep the language row out of it.")]
        [SerializeField] GameObject[] desktopOnlyRows;

        public event Action Closed;

        void Awake()
        {
            FillResolutionDropdown();
            FillLanguageDropdown();

            resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
            fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
            backButton.onClick.AddListener(Close);

            ListenToOptionalRows();

            foreach (GameObject row in desktopOnlyRows)
                row.SetActive(GameSettings.DisplaySettingsSupported);
        }

        void OnEnable()
        {
            ShowCurrentSettings();
            Controls.Focus(backButton.gameObject);
        }

        void OnDisable()
        {
            GameSettings.Save();
        }

        void ListenToOptionalRows()
        {
            if (controlsButton != null)
                controlsButton.onClick.AddListener(ShowControls);

            if (resetSaveButton != null)
                resetSaveButton.onClick.AddListener(AskToResetSave);

            if (languageDropdown != null)
                languageDropdown.onValueChanged.AddListener(OnLanguageChanged);

            if (pixelFontToggle != null)
                pixelFontToggle.onValueChanged.AddListener(OnPixelFontChanged);

            if (textSizeSlider != null)
                textSizeSlider.onValueChanged.AddListener(OnTextSizeChanged);
        }

        void FillResolutionDropdown()
        {
            var names = new List<string>();
            foreach (Resolution option in GameSettings.Resolutions)
                names.Add($"{option.width} x {option.height}");

            resolutionDropdown.ClearOptions();
            resolutionDropdown.AddOptions(names);
        }

        void FillLanguageDropdown()
        {
            if (languageDropdown == null)
                return;

            var names = new List<string>();
            foreach (Language option in Languages)
                names.Add(Loc.NameOf(option));

            languageDropdown.ClearOptions();
            languageDropdown.AddOptions(names);
        }

        static void OnResolutionChanged(int index) => GameSettings.ResolutionIndex = index;

        static void OnFullscreenChanged(bool isOn) => GameSettings.IsFullscreen = isOn;

        static void OnPixelFontChanged(bool isOn) => GameSettings.UsesPixelFont = isOn;

        void OnVolumeChanged(float value)
        {
            GameSettings.Volume = value;
            UpdateVolumeLabel(value);
        }

        void UpdateVolumeLabel(float value)
        {
            if (volumeValueLabel != null)
                volumeValueLabel.text = $"{Mathf.RoundToInt(value * AsPercent)}%";
        }

        void OnTextSizeChanged(float value)
        {
            GameSettings.TextSize = Mathf.Round(value / TextSizeStep) * TextSizeStep;
            UpdateTextSizeLabel();
        }

        void UpdateTextSizeLabel()
        {
            if (textSizeValueLabel != null)
                textSizeValueLabel.text = $"{Mathf.RoundToInt(GameSettings.TextSize * AsPercent)}%";
        }

        void Close() => Closed?.Invoke();

        static void ShowControls() => UI.ControlsScreen.Open();

        static void AskToResetSave() => UI.ResetSaveScreen.Open();

        static void OnLanguageChanged(int index)
        {
            if (index < 0 || index >= Languages.Length)
                return;

            Loc.Set(Languages[index]);
        }

        void ShowCurrentSettings()
        {
            resolutionDropdown.SetValueWithoutNotify(GameSettings.ResolutionIndex);
            fullscreenToggle.SetIsOnWithoutNotify(GameSettings.IsFullscreen);
            volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
            UpdateVolumeLabel(GameSettings.Volume);

            if (languageDropdown != null)
                languageDropdown.SetValueWithoutNotify(Array.IndexOf(Languages, Loc.Language));

            if (pixelFontToggle != null)
                pixelFontToggle.SetIsOnWithoutNotify(GameSettings.UsesPixelFont);

            if (textSizeSlider != null)
                textSizeSlider.SetValueWithoutNotify(GameSettings.TextSize);

            UpdateTextSizeLabel();
        }
    }
}
