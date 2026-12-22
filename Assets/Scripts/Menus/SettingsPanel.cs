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

        [Header("Display")]
        [Tooltip("The Resolution row's dropdown.")]
        [SerializeField] TMP_Dropdown resolutionDropdown;

        [Tooltip("The Fullscreen row's toggle.")]
        [SerializeField] Toggle fullscreenToggle;

        [Tooltip("Rows hidden on consoles; keep the language row out of it.")]
        [SerializeField] GameObject[] desktopOnlyRows;

        [Header("Sound")]
        [Tooltip("The Volume row's slider.")]
        [SerializeField] Slider volumeSlider;

        [Tooltip("Shows the volume as a percentage.")]
        [SerializeField] TMP_Text volumeValueLabel;

        [Header("Text")]
        [Tooltip("The Language row's dropdown; empty hides the row.")]
        [SerializeField] TMP_Dropdown languageDropdown;

        [Tooltip("The Pixel Font row's toggle; empty hides the row.")]
        [SerializeField] Toggle pixelFontToggle;

        [Tooltip("The Text Size row's slider, whose Min 1 and Max up to 2 are set on the Slider.")]
        [SerializeField] Slider textSizeSlider;

        [Tooltip("Shows the text size as a percentage.")]
        [SerializeField] TMP_Text textSizeValueLabel;

        [Header("Buttons")]
        [Tooltip("Goes back to the menu this panel was opened from.")]
        [SerializeField] Button backButton;

        [Tooltip("Opens a sheet of every button, keyboard and controller side by side.")]
        [SerializeField] Button controlsButton;

        [Tooltip("Asks, then wipes every spell, all the Knowledge and every heart.")]
        [SerializeField] Button resetSaveButton;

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
