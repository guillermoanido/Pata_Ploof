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

        [Header("Rig")]
        [Tooltip("The potion's picture. It ships without one: drag your potion sprite into this " +
                 "Image's Source Image and the picture shows instead of the word.")]
        public Image icon;

        [Tooltip("The word shown while Icon has no sprite, so the numbers still say what they " +
                 "count. Its words are the 'hud.potions' line in Game Text. Optional.")]
        public GameObject word;

        [Tooltip("The digits for how many potions have been found.")]
        public DigitRow foundDigits = new DigitRow();

        [Tooltip("The digits for how many there are, from Total in Resources/Potion Hunt.")]
        public DigitRow totalDigits = new DigitRow();

        [Header("Flare")]
        [Tooltip("Switched on each time a potion is found: a child whose own animation plays once " +
                 "and fades out.")]
        public GameObject foundLook;

        [Tooltip("Switched on instead for the last potion: a bigger one.")]
        public GameObject allFoundLook;

        [Header("Reward")]
        [Tooltip("Seconds between finding the last potion and the message about the reward, so " +
                 "the flare and the new golden heart can be seen first. It waits for any menu to " +
                 "close, and for the next level if the wizard dies or leaves first.")]
        [Min(0f)] public float secondsBeforeMessage = 1.5f;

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
