using System.Collections.Generic;
using System.IO;
using FallingWizard.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.EditorTools
{
    public static class LevelCatalogueBaker
    {
        const string AssetPath = "Assets/Resources/" + LevelCatalogue.ResourcePath + ".asset";
        const string MenuPath = "Tools/Falling Wizard/Rebuild Level Catalogue";

        [MenuItem(MenuPath)]
        public static void BakeEveryLevel() => BakeLevels(ListLevelPaths());

        public static void BakeLevels(List<string> scenePaths)
        {
            var saved = AssetDatabase.LoadAssetAtPath<LevelCatalogue>(AssetPath);
            var fresh = ScriptableObject.CreateInstance<LevelCatalogue>();

            foreach (string scenePath in ListLevelPaths())
            {
                if (saved == null || scenePaths.Contains(scenePath))
                    AddLevel(fresh, scenePath);
                else
                    KeepLevel(fresh, saved.Find(NameOf(scenePath)));
            }

            fresh.levels.Sort((a, b) => string.CompareOrdinal(a.sceneName, b.sceneName));
            SaveIfChanged(saved, fresh);
            Object.DestroyImmediate(fresh);
        }

        public static List<string> ListLevelPaths()
        {
            var paths = new List<string>();

            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled && File.Exists(scene.path))
                    paths.Add(scene.path);
            }

            return paths;
        }

        [MenuItem(MenuPath, true)]
        static bool CanBake() => !EditorApplication.isPlayingOrWillChangePlaymode;

        static string NameOf(string scenePath) => Path.GetFileNameWithoutExtension(scenePath);

        static void KeepLevel(LevelCatalogue catalogue, LevelCatalogue.Level level)
        {
            if (level != null)
                catalogue.levels.Add(level);
        }

        static void AddLevel(LevelCatalogue catalogue, string scenePath)
        {
            var level = new LevelCatalogue.Level { sceneName = NameOf(scenePath) };
            Scene scene = EditorSceneManager.OpenPreviewScene(scenePath);

            try
            {
                foreach (GameObject root in scene.GetRootGameObjects())
                    AddThingsUnder(root, level);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
            }

            if (level.things.Count == 0)
                return;

            level.things.Sort(Compare);
            catalogue.levels.Add(level);
        }

        static void AddThingsUnder(GameObject root, LevelCatalogue.Level level)
        {
            foreach (Pickup pickup in root.GetComponentsInChildren<Pickup>(true))
            {
                if (pickup.gameObject.activeInHierarchy)
                    Add(level, KindOf(pickup), pickup.KeyIn(level.sceneName), pickup);
            }

            foreach (MagicDoor door in root.GetComponentsInChildren<MagicDoor>(true))
            {
                if (door.gameObject.activeInHierarchy)
                    Add(level, Findable.Secret, door.KeyIn(level.sceneName), door);
            }
        }

        static Findable KindOf(Pickup pickup)
        {
            if (pickup.GetComponentInParent<TimedReward>(true) != null)
                return Findable.Timed;

            switch (pickup.gives)
            {
                case Pickup.Gift.Heart:
                    return Findable.Heart;
                case Pickup.Gift.Potion:
                    return Findable.Potion;
                case Pickup.Gift.Spell:
                    return Findable.Spell;
                default:
                    return Findable.Knowledge;
            }
        }

        static void Add(LevelCatalogue.Level level, Findable kind, string key, Component source)
        {
            foreach (LevelCatalogue.Thing thing in level.things)
            {
                if (thing.key != key)
                    continue;

                Debug.LogWarning($"Two things in '{level.sceneName}' are both remembered as '{key}', so " +
                                 $"taking one takes the other ('{source.name}'). Move one of them, or " +
                                 "give a pickup its own Id.");
                return;
            }

            level.things.Add(new LevelCatalogue.Thing { kind = kind, key = key });
        }

        static int Compare(LevelCatalogue.Thing a, LevelCatalogue.Thing b) =>
            a.kind != b.kind ? a.kind.CompareTo(b.kind) : string.CompareOrdinal(a.key, b.key);

        static void SaveIfChanged(LevelCatalogue saved, LevelCatalogue fresh)
        {
            if (saved == null)
            {
                saved = ScriptableObject.CreateInstance<LevelCatalogue>();
                AssetDatabase.CreateAsset(saved, AssetPath);
            }
            else if (JsonUtility.ToJson(saved) == JsonUtility.ToJson(fresh))
            {
                return;
            }

            saved.levels = new List<LevelCatalogue.Level>(fresh.levels);
            EditorUtility.SetDirty(saved);
            AssetDatabase.SaveAssetIfDirty(saved);
        }
    }
}
