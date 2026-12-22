using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class ButtonPrompt : MonoBehaviour
    {
        [Tooltip("Input action to show, like Player/Spell1; empty when a script picks it.")]
        [SerializeField] string action = "";

        [Tooltip("Whose button to show; Current follows the last device used.")]
        [SerializeField] Device device = Device.Current;

        [Header("Rig")]
        [Tooltip("Shows the button's picture from Resources/Button Icons.")]
        [SerializeField] Image icon;

        [Tooltip("The button's name in words, shown when Button Icons has no picture for it.")]
        [SerializeField] TextMeshProUGUI fallback;

        InputAction shown;

        void OnEnable()
        {
            Core.Controls.SchemeChanged += Refresh;
            Refresh();
        }

        void OnDisable() => Core.Controls.SchemeChanged -= Refresh;

        public void Show(InputAction input)
        {
            shown = input;
            Refresh();
        }

        void Refresh()
        {
            InputAction input = FindAction();
            string scheme = PickScheme();
            Sprite picture = ButtonIcons.For(input, scheme);

            ShowPicture(picture);
            ShowWords(picture == null ? Core.Controls.GlyphFor(input, scheme) : string.Empty);
        }

        InputAction FindAction()
        {
            if (shown != null)
                return shown;

            return string.IsNullOrEmpty(action) ? null : Core.Controls.Lookup(action);
        }

        string PickScheme()
        {
            switch (device)
            {
                case Device.Keyboard:
                    return Core.Controls.KeyboardScheme;
                case Device.Controller:
                    return Core.Controls.GamepadScheme;
                default:
                    return Core.Controls.Scheme;
            }
        }

        void ShowPicture(Sprite picture)
        {
            if (icon == null)
                return;

            icon.sprite = picture;
            icon.enabled = picture != null;
        }

        void ShowWords(string words)
        {
            if (fallback == null)
                return;

            fallback.text = words;
            fallback.enabled = !string.IsNullOrEmpty(words);
        }

        public enum Device
        {
            Current,
            Keyboard,
            Controller,
        }
    }
}
