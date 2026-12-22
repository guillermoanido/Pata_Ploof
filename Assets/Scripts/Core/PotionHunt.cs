using UnityEngine;

namespace FallingWizard.Core
{
    [CreateAssetMenu(menuName = "Falling Wizard/Potion Hunt", fileName = "Potion Hunt")]
    public class PotionHunt : ScriptableObject
    {
        const string ResourcePath = "Potion Hunt";

        [Header("Hunt")]
        [Tooltip("Potions to find in the whole tower for the reward; 0 switches the hunt off.")]
        [SerializeField, Min(0)] int total = 9;

        [Header("Reward")]
        [Tooltip("Golden hearts kept on every run once every potion is found.")]
        [SerializeField, Min(0)] int rewardHearts = 1;

        static PotionHunt loaded;

        public static int Total => Load() != null ? loaded.total : 0;

        public static int RewardHearts => Load() != null ? loaded.rewardHearts : 0;

        static PotionHunt Load()
        {
            if (loaded == null)
                loaded = Resources.Load<PotionHunt>(ResourcePath);

            return loaded;
        }
    }
}
