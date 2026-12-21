using FallingWizard.Core;
using UnityEngine;

namespace FallingWizard.World
{
    public class DayLight : MonoBehaviour
    {
        [Tooltip("Which time of day shows. Random picks one when a run starts and keeps it until " +
                 "the wizard dies; the next run gets a different one. The others force that " +
                 "time, which is the way to look at one while you tune its light.")]
        public Pick pick = Pick.Random;

        [Tooltip("A child shown in the early day and hidden the rest of the time. It holds that " +
                 "time's Global Light 2D: set its colour and intensity there. Anything else you " +
                 "put under it, a sky of your own for example, shows and hides with it.")]
        public GameObject earlyDay;

        [Tooltip("The same, for midday.")]
        public GameObject midday;

        [Tooltip("The same, for the late day.")]
        public GameObject lateDay;

        static Pick lastPicked = Pick.Random;

        void Awake()
        {
            Pick now = pick != Pick.Random ? pick : FindTheTimeOfThisRun();

            Show(earlyDay, false);
            Show(midday, false);
            Show(lateDay, false);
            Show(LookOf(now), true);
        }

        static Pick FindTheTimeOfThisRun()
        {
            if (Progress.TimeOfDay < (int)Pick.EarlyDay || Progress.TimeOfDay > (int)Pick.LateDay)
                Progress.SetTimeOfDay((int)PickAnother());

            lastPicked = (Pick)Progress.TimeOfDay;
            return lastPicked;
        }

        static Pick PickAnother()
        {
            Pick picked = PickAny();

            while (picked == lastPicked)
                picked = PickAny();

            return picked;
        }

        static Pick PickAny() => (Pick)Random.Range((int)Pick.EarlyDay, (int)Pick.LateDay + 1);

        static void Show(GameObject look, bool isShown)
        {
            if (look != null)
                look.SetActive(isShown);
        }

        GameObject LookOf(Pick time)
        {
            if (time == Pick.EarlyDay)
                return earlyDay;

            return time == Pick.LateDay ? lateDay : midday;
        }

        public enum Pick
        {
            Random,
            EarlyDay,
            Midday,
            LateDay,
        }
    }
}
