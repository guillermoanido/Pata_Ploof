using UnityEngine;

namespace FallingWizard.Core
{
    [CreateAssetMenu(menuName = "Falling Wizard/Potion Hunt", fileName = "Potion Hunt")]
    public class PotionHunt : ScriptableObject
    {
        const string ResourcePath = "Potion Hunt";

        [Tooltip("How many potions there are to find in the whole tower. Finding this many gives " +
                 "the reward, and the HUD shows it after the slash. Keep it the same as the " +
                 "number of Potion prefabs in the levels: pressing Play or building warns in the " +
                 "Console when the two disagree. 0 switches the hunt off.")]
        [Min(0)] public int total = 9;

        [Tooltip("Golden hearts given, for good, when every potion has been found. The wizard has " +
                 "them on every run from then on, on top of what Heart Upgrades can add.")]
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
