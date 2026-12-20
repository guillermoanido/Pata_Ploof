using System;
using FallingWizard.World;
using TMPro;
using UnityEngine;

namespace FallingWizard.Menus
{
    public class LevelFindings : MonoBehaviour
    {
        [Tooltip("The level's name at the top. The words are 'levels.findings' in Game Text, where " +
                 "{0} is the number on the level's button, unless the level has a Title Key of its " +
                 "own in the Worlds list.")]
        public TMP_Text title;

        [Tooltip("Shown instead of the rows while the level is locked, so it does not give away " +
                 "what is in there.")]
        public GameObject lockedNote;

        [Tooltip("One row for each kind of thing to find. A row hides itself in a level that has " +
                 "none of its kind.")]
        public Row[] rows = new Row[0];

        public void Show(string levelName, LevelCatalogue.Level level, bool isOpen)
        {
            title.text = levelName;

            if (lockedNote != null)
                lockedNote.SetActive(!isOpen);

            foreach (Row row in rows)
                row.Show(isOpen ? level : null);
        }

        [Serializable]
        public class Row
        {
            [Tooltip("What this row counts. Secrets are Magic Doors opened with Telekinesis. Timed " +
                     "is every pickup inside a Timed Reward, which counts here and nowhere else.")]
            public Findable kind;

            [Tooltip("The row itself, with your icon and name on it.")]
            public GameObject look;

            [Tooltip("Where found / total is written.")]
            public TMP_Text count;

            [Tooltip("A child of the row, shown once everything in the row has been found.")]
            public GameObject finishedLook;

            public void Show(LevelCatalogue.Level level)
            {
                int total = level != null ? level.CountAll(kind) : 0;

                look.SetActive(total > 0);

                if (total == 0)
                    return;

                int found = level.CountFound(kind);

                count.text = $"{found}/{total}";

                if (finishedLook != null)
                    finishedLook.SetActive(found == total);
            }
        }
    }
}
