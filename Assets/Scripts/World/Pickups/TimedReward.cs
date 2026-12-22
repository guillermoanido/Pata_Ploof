using System;
using UnityEngine;

namespace FallingWizard.World
{
    public class TimedReward : MonoBehaviour
    {
        const int SecondsPerMinute = 60;
        const int SecondsPerTen = 10;

        [Header("Time Limit")]
        [Tooltip("Seconds from the level start, paused with the game, before the rewards fade " +
                 "out of reach.")]
        [Min(1f)] [SerializeField] float secondsAllowed = 60f;

        [Header("Rewards")]
        [Tooltip("Each pickup with the faded copy that replaces it when time runs out, unless " +
                 "it was already taken.")]
        [SerializeField] Reward[] rewards = new Reward[0];

        [Header("Timer")]
        [Tooltip("Child timer above the rewards that stays on until every reward has been " +
                 "taken.")]
        [SerializeField] GameObject timer;

        [Tooltip("The digits shown while the timer counts up.")]
        [SerializeField] Clock runningClock = new Clock();

        [Tooltip("The digits shown once time is up, reading Seconds Allowed.")]
        [SerializeField] Clock stoppedClock = new Clock();

        [NonSerialized] bool hasStopped;

        void Update()
        {
            if (!hasStopped)
                RunTheClock();

            if (timer != null)
                timer.SetActive(IsAnyRewardLeft());
        }

        void RunTheClock()
        {
            if (Time.timeSinceLevelLoad < secondsAllowed)
                runningClock.ShowTime(Mathf.FloorToInt(Time.timeSinceLevelLoad));
            else
                StopTheClock();
        }

        void StopTheClock()
        {
            hasStopped = true;

            FadeTheRewards();

            runningClock.Switch(false);
            stoppedClock.Switch(true);
            stoppedClock.ShowTime(Mathf.CeilToInt(secondsAllowed));
        }

        void FadeTheRewards()
        {
            foreach (Reward reward in rewards)
            {
                if (reward.Pickup == null || IsOnItsWayToTheWizard(reward.Pickup))
                    continue;

                reward.Pickup.SetActive(false);

                if (reward.FadedLook != null)
                    reward.FadedLook.SetActive(true);
            }
        }

        static bool IsOnItsWayToTheWizard(GameObject pickup) =>
            pickup.GetComponent<PulledPickup>() != null;

        bool IsAnyRewardLeft()
        {
            foreach (Reward reward in rewards)
            {
                if (reward.Pickup != null)
                    return true;
            }

            return false;
        }

        [Serializable]
        public class Reward
        {
            [Tooltip("The pickup the wizard can grab while there is still time.")]
            [SerializeField] GameObject pickup;

            [Tooltip("Child shown once time runs out.")]
            [SerializeField] GameObject fadedLook;

            public GameObject Pickup => pickup;

            public GameObject FadedLook => fadedLook;
        }

        [Serializable]
        public class Clock
        {
            const int NothingShownYet = -1;

            [Tooltip("The child object holding this clock's digits.")]
            [SerializeField] GameObject face;

            [Tooltip("The minutes digit: one child object per number, starting at 0.")]
            [SerializeField] GameObject[] minutes = new GameObject[0];

            [Tooltip("The tens of seconds digit: one child object per number, starting at 0.")]
            [SerializeField] GameObject[] tens = new GameObject[0];

            [Tooltip("The seconds digit: one child object per number, starting at 0.")]
            [SerializeField] GameObject[] ones = new GameObject[0];

            [NonSerialized] int shownSeconds = NothingShownYet;

            public void Switch(bool isOn)
            {
                if (face != null)
                    face.SetActive(isOn);
            }

            public void ShowTime(int seconds)
            {
                if (seconds == shownSeconds)
                    return;

                shownSeconds = seconds;

                int secondsPastTheMinute = seconds % SecondsPerMinute;

                ShowDigit(minutes, seconds / SecondsPerMinute);
                ShowDigit(tens, secondsPastTheMinute / SecondsPerTen);
                ShowDigit(ones, secondsPastTheMinute % SecondsPerTen);
            }

            static void ShowDigit(GameObject[] digits, int number)
            {
                for (int i = 0; i < digits.Length; i++)
                {
                    if (digits[i] != null)
                        digits[i].SetActive(i == number);
                }
            }
        }
    }
}
