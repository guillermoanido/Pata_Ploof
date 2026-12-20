using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.World
{
    public enum Findable
    {
        Heart,
        Secret,
        Knowledge,
        Potion,
        Timed,
        Spell,
    }

    public class LevelCatalogue : ScriptableObject
    {
        public const string ResourcePath = "Level Catalogue";

        [Tooltip("Everything there is to find in each level, so the Level Select can say what is " +
                 "still missing without loading the level. The editor writes this list by itself " +
                 "whenever a level is saved, so changes made here by hand do not last.")]
        public List<Level> levels = new List<Level>();

        public Level Find(string sceneName)
        {
            foreach (Level level in levels)
            {
                if (level.sceneName == sceneName)
                    return level;
            }

            return null;
        }

        [Serializable]
        public class Level
        {
            [Tooltip("The scene these things are in.")]
            public string sceneName;

            public List<Thing> things = new List<Thing>();

            public bool IsEverythingFound
            {
                get
                {
                    foreach (Thing thing in things)
                    {
                        if (!thing.IsFound)
                            return false;
                    }

                    return things.Count > 0;
                }
            }

            public int CountAll(Findable kind)
            {
                int count = 0;

                foreach (Thing thing in things)
                {
                    if (thing.kind == kind)
                        count++;
                }

                return count;
            }

            public int CountFound(Findable kind)
            {
                int count = 0;

                foreach (Thing thing in things)
                {
                    if (thing.kind == kind && thing.IsFound)
                        count++;
                }

                return count;
            }
        }

        [Serializable]
        public class Thing
        {
            [Tooltip("Which row of the Level Select panel it counts in.")]
            public Findable kind;

            [Tooltip("The name the save remembers it by once it has been found.")]
            public string key;

            public bool IsFound => Pickup.IsCollected(key);
        }
    }
}
