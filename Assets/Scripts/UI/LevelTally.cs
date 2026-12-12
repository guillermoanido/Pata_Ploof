using System;
using FallingWizard.Core;
using TMPro;
using UnityEngine;

namespace FallingWizard.UI
{
    public class LevelTally : MonoBehaviour
    {
        const string CountFormat = "{0} / {1}";

        [Tooltip("One row per kind of thing a level can hold: rewards, secrets, timed rewards " +
                 "and potions. Each row is a child holding your own icon and a text. Add, " +
                 "remove or reorder rows freely - nothing else depends on the order.")]
        public Row[] rows = new Row[0];

        public void Show(string sceneName)
        {
            foreach (Row row in rows)
                row.Show(sceneName);
        }

        [Serializable]
        public class Row
        {
            [Tooltip("What this row counts. A Reward is a Knowledge or Heart pickup lying in the " +
                     "open, a Secret is a Magic Door with Counts As Secret ticked, a Timed " +
                     "Reward is a pickup listed on a Timed Reward, and a Potion is a Potion " +
                     "pickup.")]
            public Find counts;

            [Tooltip("The child holding this row's icon and text. It is switched off for a " +
                     "level that has none of these, so an empty count never shows.")]
            public GameObject row;

            [Tooltip("The text that reads how many were found out of how many there are, like " +
                     "2 / 5.")]
            public TMP_Text label;

            public void Show(string sceneName)
            {
                int total = LevelTotals.CountIn(sceneName, counts);

                if (row != null)
                    row.SetActive(total > 0);

                if (label != null)
                    label.text = string.Format(CountFormat, Progress.FoundIn(sceneName, counts), total);
            }
        }
    }
}
