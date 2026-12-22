using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class PotionCounter : MonoBehaviour
    {
        const int NothingShownYet = -1;

        [Header("Reward")]
        [Tooltip("Seconds after the last potion before the reward message shows.")]
        [Min(0f)] [SerializeField] float secondsBeforeMessage = 1.5f;

        [Header("Flare")]
        [Tooltip("Child switched on each time a potion is found; its own animation plays once.")]
        [SerializeField] GameObject foundLook;

        [Tooltip("Child switched on instead for the last potion.")]
        [SerializeField] GameObject allFoundLook;

        [Header("Rig")]
        [Tooltip("The potion's picture; the Word shows instead while it has no sprite.")]
        [SerializeField] Image icon;

        [Tooltip("Shown while Icon has no sprite; optional.")]
        [SerializeField] GameObject word;

        [Tooltip("The digits for how many potions have been found.")]
        [SerializeField] DigitRow foundDigits = new DigitRow();

        [Tooltip("The digits for how many potions there are in all.")]
        [SerializeField] DigitRow totalDigits = new DigitRow();

        int shown = NothingShownYet;
        float secondsWaited;

        void Awake()
        {
            SwitchLook(foundLook, false);
            SwitchLook(allFoundLook, false);
        }

        void LateUpdate()
        {
            ShowPictureOrWord();
            ShowCount(Mathf.Min(Keepsakes.PotionCount, PotionHunt.Total), PotionHunt.Total);
            TellAboutTheReward();
        }

        void ShowPictureOrWord()
        {
            bool hasPicture = icon != null && icon.sprite != null;

            if (icon != null)
                icon.gameObject.SetActive(hasPicture);

            SwitchLook(word, !hasPicture);
        }

        void ShowCount(int found, int total)
        {
            foundDigits.Show(found);
            totalDigits.Show(total);

            if (shown != NothingShownYet && found > shown)
                Flare(found >= total);

            shown = found;
        }

        void Flare(bool isLast)
        {
            GameObject look = isLast && allFoundLook != null ? allFoundLook : foundLook;

            SwitchLook(foundLook, false);
            SwitchLook(allFoundLook, false);
            SwitchLook(look, true);
        }

        void TellAboutTheReward()
        {
            if (!Keepsakes.IsRewardNews || !CanInterrupt())
                return;

            secondsWaited += Time.deltaTime;

            if (secondsWaited < secondsBeforeMessage)
                return;

            Keepsakes.MarkRewardTold();

            ChoiceScreen screen = ChoiceScreen.Open(Loc.Get(Loc.Keys.PotionsTitle),
                Loc.Get(Loc.Keys.PotionsBlurb));

            if (screen != null)
                screen.Choice(Loc.Get(Loc.Keys.PotionsCarryOn), screen.Close);
        }

        static bool CanInterrupt()
        {
            PlayerCharacter wizard = PlayerCharacter.Instance;

            return !Game.IsPaused && !Ui.IsModalOpen &&
                   wizard != null && wizard.Logic.health.IsAlive;
        }

        static void SwitchLook(GameObject look, bool isShown)
        {
            if (look != null)
                look.SetActive(isShown);
        }
    }
}
