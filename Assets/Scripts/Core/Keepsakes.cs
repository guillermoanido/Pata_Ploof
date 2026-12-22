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
        static readonly GuardedSaveFile file = new GuardedSaveFile(FileName, "potions");

        public static int PotionCount => potions.Count;

        public static bool IsRewardNews { get; private set; }

        public static int PermanentHearts => HasReward ? PotionHunt.RewardHearts : 0;

        static bool HasReward { get; set; }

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
            file.Delete();
        }

        static void EarnRewardIfComplete()
        {
            if (HasReward || PotionHunt.Total <= 0 || PotionCount < PotionHunt.Total)
                return;

            HasReward = true;
            IsRewardNews = true;
        }

        static void Save() => file.Write(Pack());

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
            if (file.Read(out SaveData data) == SaveRead.Loaded)
                Unpack(data);
        }

        static void Unpack(SaveData data)
        {
            Clear();

            HasReward = data.hasReward;
            IsRewardNews = data.isRewardNews;

            AddPotions(data.potions);
            EarnRewardIfComplete();
        }

        static void AddPotions(List<string> keys)
        {
            if (keys == null)
                return;

            foreach (string key in keys)
            {
                if (!string.IsNullOrEmpty(key))
                    potions.Add(key);
            }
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
