using UnityEngine;

namespace FallingWizard.Core
{
    [CreateAssetMenu(menuName = "Falling Wizard/Potion Hunt", fileName = "Potion Hunt")]
    public class PotionHunt : ScriptableObject
    {
        const string ResourcePath = "Potion Hunt";

        [Tooltip("Potions to find in the whole tower; finding them all gives the reward. Keep it " +
                 "equal to the Potion prefabs placed (Play warns if not). 0 switches the hunt off.")]
        [Min(0)] public int total = 9;

        [Tooltip("Golden hearts kept on every run once every potion is found.")]
        [Min(0)] public int rewardHearts = 1;

        static PotionHunt loaded;

        public static int Total => Load() != null ? Load().total : 0;

        public static int RewardHearts => Load() != null ? Load().rewardHearts : 0;

        static PotionHunt Load()
        {
            if (loaded == null)
                loaded = Resources.Load<PotionHunt>(ResourcePath);

            return loaded;
        }
    }
}
