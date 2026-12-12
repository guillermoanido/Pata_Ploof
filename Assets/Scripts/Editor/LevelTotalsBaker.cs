using System.Collections.Generic;
using System.IO;
using FallingWizard.Core;
using FallingWizard.Player;
using FallingWizard.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.EditorTools
{
    [InitializeOnLoad]
    public static class LevelTotalsBaker
    {
        const string AssetPath = "Assets/Resources/" + LevelTotals.ResourcePath + ".asset";

        const string SceneFilter = "t:Scene";

        static LevelTotalsBaker()
        {
            EditorSceneManager.sceneSaved -= CountLevel;
            EditorSceneManager.sceneSaved += CountLevel;
        }

        static void CountLevel(Scene scene)
        {
            if (FindAll<PlayerCharacter>(scene).Count == 0)
                return;

            LevelTotals totals = FindOrCreateTotals();
            var counted = new LevelTotals.Entry { sceneName = scene.name };

            CountPickups(scene, counted);
            CountSecrets(scene, counted);

            bool hasChanged = Store(totals, counted);
            hasChanged |= ForgetMissingScenes(totals);

            if (!hasChanged)
                return;

            EditorUtility.SetDirty(totals);
            AssetDatabase.SaveAssetIfDirty(totals);
        }

        static List<T> FindAll<T>(Scene scene) where T : Component
        {
            var found = new List<T>();

            foreach (GameObject root in scene.GetRootGameObjects())
                found.AddRange(root.GetComponentsInChildren<T>(true));

            return found;
        }

        static LevelTotals FindOrCreateTotals()
        {
            var totals = AssetDatabase.LoadAssetAtPath<LevelTotals>(AssetPath);

            if (totals != null)
                return totals;

            totals = ScriptableObject.CreateInstance<LevelTotals>();
            AssetDatabase.CreateAsset(totals, AssetPath);
            return totals;
        }

        static void CountPickups(Scene scene, LevelTotals.Entry counted)
        {
            foreach (Pickup pickup in FindAll<Pickup>(scene))
            {
                if (!pickup.enabled || !pickup.gameObject.activeInHierarchy)
                    continue;

                switch (pickup.Kind)
                {
                    case Find.Potion:
                        counted.potions++;
                        break;
                    case Find.TimedReward:
                        counted.timedRewards++;
                        break;
                    default:
                        counted.rewards++;
                        break;
                }
            }
        }

        static void CountSecrets(Scene scene, LevelTotals.Entry counted)
        {
            foreach (MagicDoor door in FindAll<MagicDoor>(scene))
            {
                if (door.countsAsSecret && door.gameObject.activeInHierarchy)
                    counted.secrets++;
            }
        }

        static bool Store(LevelTotals totals, LevelTotals.Entry counted)
        {
            LevelTotals.Entry stored = totals.EntryFor(counted.sceneName);

            if (stored == null)
            {
                totals.levels.Add(counted);
                totals.levels.Sort((a, b) => string.CompareOrdinal(a.sceneName, b.sceneName));
                return true;
            }

            if (stored.rewards == counted.rewards && stored.secrets == counted.secrets &&
                stored.timedRewards == counted.timedRewards && stored.potions == counted.potions)
                return false;

            stored.rewards = counted.rewards;
            stored.secrets = counted.secrets;
            stored.timedRewards = counted.timedRewards;
            stored.potions = counted.potions;
            return true;
        }

        static bool ForgetMissingScenes(LevelTotals totals)
        {
            var sceneNames = new HashSet<string>();

            foreach (string guid in AssetDatabase.FindAssets(SceneFilter))
                sceneNames.Add(Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guid)));

            return totals.levels.RemoveAll(entry => !sceneNames.Contains(entry.sceneName)) > 0;
        }
    }
}
