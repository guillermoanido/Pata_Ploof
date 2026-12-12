using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.Core
{
    public enum Find
    {
        Reward,
        Secret,
        TimedReward,
        Potion,
    }

    [CreateAssetMenu(menuName = "Falling Wizard/Level Totals", fileName = "Level Totals")]
    public class LevelTotals : ScriptableObject
    {
        public const string ResourcePath = "Level Totals";

        [Tooltip("How many rewards, secrets, timed rewards and potions each level holds - the " +
                 "second number of every count on the Level Select. Never type in here: a " +
                 "level's row is counted again by itself every time its scene is saved.")]
        public List<Entry> levels = new List<Entry>();

        static LevelTotals loaded;

        public static int CountIn(string sceneName, Find kind)
        {
            if (loaded == null)
                loaded = Resources.Load<LevelTotals>(ResourcePath);

            Entry entry = loaded != null ? loaded.EntryFor(sceneName) : null;

            return entry != null ? entry.CountOf(kind) : 0;
        }

        public Entry EntryFor(string sceneName)
        {
            foreach (Entry entry in levels)
            {
                if (entry.sceneName == sceneName)
                    return entry;
            }

            return null;
        }

        [Serializable]
        public class Entry
        {
            [Tooltip("The level's scene name.")]
            public string sceneName;

            [Tooltip("Knowledge and Heart pickups lying in the open.")]
            [Min(0)] public int rewards;

            [Tooltip("Magic Doors with Counts As Secret ticked.")]
            [Min(0)] public int secrets;

            [Tooltip("Pickups listed on a Timed Reward.")]
            [Min(0)] public int timedRewards;

            [Tooltip("Potion pickups.")]
            [Min(0)] public int potions;

            public int CountOf(Find kind)
            {
                switch (kind)
                {
                    case Find.Secret:
                        return secrets;
                    case Find.TimedReward:
                        return timedRewards;
                    case Find.Potion:
                        return potions;
                    default:
                        return rewards;
                }
            }
        }
    }
}
