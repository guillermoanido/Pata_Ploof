using System;
using FallingWizard.World;
using TMPro;
using UnityEngine;

namespace FallingWizard.Menus
{
    public class LevelFindings : MonoBehaviour
    {
        [Tooltip("One row per kind of thing to find; a row hides in a level with none of its kind.")]
        [SerializeField] Row[] rows = new Row[0];

        [Header("Rig")]
        [Tooltip("Where the level's name is written.")]
        [SerializeField] TMP_Text title;

        [Tooltip("Shown instead of the rows while the level is locked, to keep its secrets.")]
        [SerializeField] GameObject lockedNote;

        public void Show(string levelName, LevelCatalogue.Level level, bool isOpen)
        {
            title.text = levelName;

            if (lockedNote != null)
                lockedNote.SetActive(!isOpen);

            foreach (Row row in rows)
                row.Show(isOpen ? level : null);
        }

        public void ShowTitle(bool isShown) => title.gameObject.SetActive(isShown);

        [Serializable]
        public class Row
        {
            [Tooltip("What this row counts, such as Secrets (Magic Doors) or Timed pickups.")]
            [SerializeField] Findable kind;

            [Tooltip("The row itself, with your icon and name on it.")]
            [SerializeField] GameObject look;

            [Tooltip("Where found / total is written.")]
            [SerializeField] TMP_Text count;

            [Tooltip("Child of the row shown once everything in the row has been found.")]
            [SerializeField] GameObject finishedLook;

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
