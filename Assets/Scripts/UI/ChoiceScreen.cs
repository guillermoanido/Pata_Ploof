using System;
using FallingWizard.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class ChoiceScreen : MonoBehaviour
    {
        const string PrefabName = "Choice Screen";

        [Header("Rig")]
        public TextMeshProUGUI title;

        [Tooltip("Hidden when a question has no blurb.")]
        public TextMeshProUGUI blurb;

        [Tooltip("The answer button copied once per answer; restyle it and every answer follows.")]
        public Button choiceTemplate;

        bool hasFocusedAChoice;

        void Awake()
        {
            if (choiceTemplate != null)
                choiceTemplate.gameObject.SetActive(false);
        }

        public static ChoiceScreen Open(string titleText, string blurbText)
        {
            var screen = Ui.OpenScreen<ChoiceScreen>(PrefabName);

            if (screen == null)
                return null;

            Game.SetPaused(true);
            Ui.ClaimScreen();
            screen.Show(titleText, blurbText);

            return screen;
        }

        public ChoiceScreen Choice(string text, Action onChosen)
        {
            var button = Ui.CopyOf(choiceTemplate.gameObject).GetComponent<Button>();
            Ui.Retext(button, text);

            if (onChosen != null)
                button.onClick.AddListener(() => onChosen());

            if (!hasFocusedAChoice)
            {
                hasFocusedAChoice = true;
                Controls.Focus(button.gameObject);
            }

            return this;
        }

        public void Close()
        {
            Ui.ReleaseScreen();
            Game.SetPaused(false);
            Destroy(gameObject);
        }

        public void CloseThen(Action next)
        {
            Ui.ReleaseScreen();
            Destroy(gameObject);
            next?.Invoke();
        }

        void Show(string titleText, string blurbText)
        {
            if (title != null)
                title.text = titleText;

            if (blurb != null)
            {
                blurb.text = blurbText;
                blurb.gameObject.SetActive(!string.IsNullOrEmpty(blurbText));
            }
        }
    }
}
