using System;
using System.Collections.Generic;
using FallingWizard.World;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace FallingWizard.EditorTools
{
    public class LevelCatalogueWatcher : AssetPostprocessor, IPreprocessBuildWithReport
    {
        const string DueLevels = "FallingWizard.LevelsToCatalogue";
        const char Separator = '|';
        const string PrefabEnding = ".prefab";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => LevelCatalogueBaker.BakeEveryLevel();

        [InitializeOnLoadMethod]
        static void Watch()
        {
            EditorBuildSettings.sceneListChanged += AskForEveryLevel;
            EditorApplication.update += BakeOnceIdle;
        }

        static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved,
                                           string[] movedFrom)
        {
            var changed = new List<string>(imported);
            changed.AddRange(moved);

            if (changed.Exists(HoldsThingsToFind))
                AskForEveryLevel();
            else
                AskFor(changed.FindAll(LevelCatalogueBaker.ListLevelPaths().Contains));
        }

        static bool HoldsThingsToFind(string path)
        {
            if (!path.EndsWith(PrefabEnding, StringComparison.OrdinalIgnoreCase))
                return false;

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);

            return prefab != null &&
                   (prefab.GetComponentInChildren<Pickup>(true) != null ||
                    prefab.GetComponentInChildren<MagicDoor>(true) != null);
        }

        static void AskForEveryLevel() => AskFor(LevelCatalogueBaker.ListLevelPaths());

        static void AskFor(List<string> scenePaths)
        {
            List<string> due = ListDueLevels();

            foreach (string scenePath in scenePaths)
            {
                if (!due.Contains(scenePath))
                    due.Add(scenePath);
            }

            SessionState.SetString(DueLevels, string.Join(Separator, due));
        }

        static List<string> ListDueLevels() =>
            new List<string>(SessionState.GetString(DueLevels, string.Empty)
                .Split(Separator, StringSplitOptions.RemoveEmptyEntries));

        static void BakeOnceIdle()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
                EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer)
                return;

            List<string> due = ListDueLevels();

            if (due.Count == 0)
                return;

            SessionState.EraseString(DueLevels);
            LevelCatalogueBaker.BakeLevels(due);
        }
    }
}
