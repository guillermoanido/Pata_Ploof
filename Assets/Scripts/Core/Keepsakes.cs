using System;
using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.Core
{
    public static class Keepsakes
    {
        const string FileName = "keepsakes.json";

        const int FormatVersion = 1;

        static readonly HashSet<string> potions = new HashSet<string>();

        static bool isSaveFileUnreadable;
        static bool hasWarnedAboutUnreadable;

        public static int PotionCount => potions.Count;

        public static bool HasReward { get; private set; }

        public static bool IsRewardNews { get; private set; }

        public static int PermanentHearts => HasReward ? PotionHunt.RewardHearts : 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => Clear();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void LoadOnPlay() => Load();

        public static bool HasPotion(string key) => !string.IsNullOrEmpty(key) && potions.Contains(key);

        public static void KeepPotion(string key)
        {
            if (string.IsNullOrEmpty(key) || !potions.Add(key))
                return;

            EarnRewardIfComplete();
            Save();
        }

        public static void MarkRewardTold()
        {
            if (!IsRewardNews)
                return;

            IsRewardNews = false;
            Save();
        }

        public static void EraseAll()
        {
            Clear();

            if (SaveFile.Delete(FileName))
                UnblockSaving();
        }

        static void EarnRewardIfComplete()
        {
            if (HasReward || PotionHunt.Total <= 0 || PotionCount < PotionHunt.Total)
                return;

            HasReward = true;
            IsRewardNews = true;
        }

        static void Save()
        {
            if (isSaveFileUnreadable)
            {
                WarnOnceAboutNotSaving();
                return;
            }

            SaveFile.Write(FileName, Pack());
        }

        static void WarnOnceAboutNotSaving()
        {
            if (hasWarnedAboutUnreadable)
                return;

            hasWarnedAboutUnreadable = true;
            Debug.LogWarning($"Not saving potions: the file at {SaveFile.PathFor(FileName)} could " +
                             "not be read when the game started, and writing a fresh one over it " +
                             "would throw away whatever is in there. Potions found this session " +
                             "will not be kept. Relaunch once whatever is holding that file has " +
                             "let go of it.");
        }

        static SaveData Pack()
        {
            var sorted = new List<string>(potions);
            sorted.Sort(StringComparer.Ordinal);

            return new SaveData
            {
                version = FormatVersion,
                potions = sorted,
                hasReward = HasReward,
                isRewardNews = IsRewardNews,
            };
        }

        static void Load()
        {
            UnblockSaving();

            switch (SaveFile.Read(FileName, out SaveData data))
            {
                case SaveRead.Loaded:
                    Unpack(data);
                    return;

                case SaveRead.Unreadable:
                    isSaveFileUnreadable = true;
                    return;
            }
        }

        static void UnblockSaving()
        {
            isSaveFileUnreadable = false;
            hasWarnedAboutUnreadable = false;
        }

        static void Unpack(SaveData data)
        {
            Clear();

            HasReward = data.hasReward;
            IsRewardNews = data.isRewardNews;

            if (data.potions != null)
                foreach (string key in data.potions)
                    if (!string.IsNullOrEmpty(key))
                        potions.Add(key);

            EarnRewardIfComplete();
        }

        static void Clear()
        {
            potions.Clear();
            HasReward = false;
            IsRewardNews = false;
        }

        [Serializable]
        class SaveData
        {
            public int version;
            public List<string> potions;
            public bool hasReward;
            public bool isRewardNews;
        }
    }
}
