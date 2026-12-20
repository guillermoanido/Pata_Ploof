using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using FallingWizard.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FallingWizard.EditorTools
{
    public class PotionCountCheck : IPreprocessBuildWithReport
    {
        const string PotionPrefabPath = "Assets/Prefabs/Potion.prefab";
        const string ObjectSeparator = "\n--- ";

        static readonly Regex IdPattern = new Regex(@"propertyPath: id\s+value: (\S.*)");

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => Check();

        [InitializeOnLoadMethod]
        static void CheckOnPlay()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        static void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingEditMode)
                Check();
        }

        static void Check()
        {
            string prefab = $"m_SourcePrefab: {{fileID: 100100000, guid: {AssetDatabase.AssetPathToGUID(PotionPrefabPath)}";
            int placed = 0;

            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled && File.Exists(scene.path))
                    placed += CountPotionsIn(scene.path, prefab);
            }

            if (placed != PotionHunt.Total)
                Debug.LogWarning($"There are {placed} Potion prefabs in the levels but Total in " +
                                 $"Assets/Resources/Potion Hunt is {PotionHunt.Total}. Set it to {placed}, " +
                                 "or the reward comes too early or never.");
        }

        static int CountPotionsIn(string scenePath, string prefab)
        {
            var ids = new HashSet<string>();
            int placed = 0;

            foreach (string block in File.ReadAllText(scenePath).Split(ObjectSeparator))
            {
                if (!block.Contains(prefab))
                    continue;

                placed++;
                WarnAboutId(scenePath, IdPattern.Match(block), ids);
            }

            return placed;
        }

        static void WarnAboutId(string scenePath, Match id, HashSet<string> ids)
        {
            if (!id.Success)
                Debug.LogWarning($"A Potion in {scenePath} has no Id, so moving it makes the game forget " +
                                 "it was found. Type one on its Pickup.");
            else if (!ids.Add(id.Groups[1].Value.Trim()))
                Debug.LogWarning($"Two Potions in {scenePath} share the Id '{id.Groups[1].Value.Trim()}', so " +
                                 "finding one takes both and the last potion can never be found. Give " +
                                 "each its own.");
        }
    }
}
