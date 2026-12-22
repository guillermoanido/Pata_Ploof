using System;
using System.Collections;
using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Localization;
using FallingWizard.UI;
using FallingWizard.World;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.Menus
{
    public class LevelSelectMenu : MonoBehaviour
    {
        [Tooltip("The worlds from the top of the tower down. Each level opens once the one " +
                 "before is completed.")]
        public World[] worlds = new World[0];

        [Header("Dotted Line")]
        [Tooltip("One dot of the line: a switched-off child of the map with your art. Empty " +
                 "draws no line.")]
        public RectTransform dot;

        [Tooltip("Distance between dots, in canvas pixels.")]
        [Min(1f)] public float dotSpacing = 15f;

        [Header("Travelling")]
        [Tooltip("One dot of the journey drawn to the picked level before it loads. Empty loads " +
                 "at once.")]
        public RectTransform travelDot;

        [Tooltip("Seconds between one travel dot and the next. Each level further down the tower " +
                 "is a longer journey.")]
        [Min(0f)] public float secondsPerDot = 0.03f;

        [Header("What Is Left To Find")]
        [Tooltip("Panel showing what was found in the highlighted level. Empty for none.")]
        public LevelFindings findings;

        [Header("Skill Screen")]
        [Tooltip("The skill screen opens before a level only once this level is completed. Empty " +
                 "always opens it.")]
        public string skillsAfterLevel = Game.FirstLevelScene;

        [NonSerialized] bool isTravelling;
        [NonSerialized] LevelCatalogue catalogue;
        [NonSerialized] Level shown;

        bool AreSkillsOpen =>
            string.IsNullOrEmpty(skillsAfterLevel) || Progress.HasCompletedLevel(skillsAfterLevel);

        void OnEnable() => Cheats.Toggled += OpenTheLevels;

        void Start()
        {
            catalogue = Resources.Load<LevelCatalogue>(LevelCatalogue.ResourcePath);
            DrawTheDottedLine();
            WireThePips();
            OpenTheLevels();
        }

        void Update()
        {
            Level pointedAt = FindLevelPointedAt();

            if (pointedAt != null && pointedAt != shown)
                ShowFindingsOf(pointedAt);
        }

        void OnDisable() => Cheats.Toggled -= OpenTheLevels;

        void DrawTheDottedLine()
        {
            if (dot == null)
                return;

            List<RectTransform> stops = StopsInOrder();

            for (int i = 1; i < stops.Count; i++)
            {
                foreach (Vector3 spot in SpotsBetween(stops[i - 1], stops[i]))
                    PlaceCopyOf(dot, spot);
            }
        }

        List<RectTransform> StopsInOrder()
        {
            var stops = new List<RectTransform>();

            foreach (World world in worlds)
            {
                foreach (Level level in world.levels)
                {
                    if (!level.isOptional)
                        stops.Add((RectTransform)level.pip.transform);
                }
            }

            return stops;
        }

        List<Vector3> SpotsBetween(RectTransform from, RectTransform to)
        {
            var spots = new List<Vector3>();
            float spacing = dotSpacing * transform.lossyScale.x;
            int steps = Mathf.RoundToInt(Vector3.Distance(from.position, to.position) / spacing);

            for (int i = 1; i < steps; i++)
            {
                Vector3 spot = Vector3.Lerp(from.position, to.position, (float)i / steps);

                if (!IsCovering(from, spot) && !IsCovering(to, spot))
                    spots.Add(spot);
            }

            return spots;
        }

        static bool IsCovering(RectTransform stop, Vector3 spot) =>
            stop.rect.Contains(stop.InverseTransformPoint(spot));

        static void PlaceCopyOf(RectTransform template, Vector3 spot)
        {
            RectTransform copy = Instantiate(template, template.parent);

            copy.position = spot;
            copy.SetSiblingIndex(template.GetSiblingIndex());
            copy.gameObject.SetActive(true);
        }

        void WireThePips()
        {
            foreach (World world in worlds)
            {
                foreach (Level level in world.levels)
                    level.pip.onClick.AddListener(() => StartTravellingTo(level));
            }
        }

        void StartTravellingTo(Level level)
        {
            if (isTravelling)
                return;

            isTravelling = true;

            if (travelDot == null)
                ShopThenPlay(level);
            else
                StartCoroutine(TravelTo(level));
        }

        void ShopThenPlay(Level level)
        {
            string scene = level.sceneName;

            if (!AreSkillsOpen || SkillScreen.Open(() => Game.LoadLevel(scene)) == null)
                Game.LoadLevel(scene);
        }

        IEnumerator TravelTo(Level level)
        {
            List<RectTransform> stops = StopsInOrder();
            int destination = stops.IndexOf((RectTransform)level.pip.transform);

            for (int i = 1; i <= destination; i++)
            {
                foreach (Vector3 spot in SpotsBetween(stops[i - 1], stops[i]))
                {
                    PlaceCopyOf(travelDot, spot);
                    yield return new WaitForSeconds(secondsPerDot);
                }
            }

            ShopThenPlay(level);
        }

        void OpenTheLevels()
        {
            Level deepestOpen = null;
            string sceneBefore = null;

            foreach (World world in worlds)
            {
                foreach (Level level in world.levels)
                {
                    if (TryOpen(level, sceneBefore))
                        deepestOpen = level;

                    if (!level.isOptional)
                        sceneBefore = level.sceneName;
                }
            }

            Controls.Focus(deepestOpen != null ? deepestOpen.pip.gameObject : null);
            MarkTheFinishedLevels();
            ShowFindingsOf(shown ?? deepestOpen);
        }

        void MarkTheFinishedLevels()
        {
            foreach (World world in worlds)
            {
                foreach (Level level in world.levels)
                {
                    LevelCatalogue.Level contents = ContentsOf(level);

                    if (level.everythingFoundLook != null)
                        level.everythingFoundLook.SetActive(level.pip.interactable && contents != null &&
                                                            contents.IsEverythingFound);
                }
            }
        }

        void ShowFindingsOf(Level level)
        {
            if (findings == null || level == null)
                return;

            shown = level;
            findings.Show(TitleOf(level), ContentsOf(level), level.pip.interactable);
        }

        static string TitleOf(Level level) =>
            string.IsNullOrEmpty(level.titleKey)
                ? Loc.Format(Loc.Keys.LevelsFindings, level.pip.GetComponentInChildren<TMP_Text>().text)
                : Loc.Get(level.titleKey);

        LevelCatalogue.Level ContentsOf(Level level) =>
            catalogue != null ? catalogue.Find(level.sceneName) : null;

        Level FindLevelPointedAt()
        {
            foreach (World world in worlds)
            {
                foreach (Level level in world.levels)
                {
                    if (IsPointedAt((RectTransform)level.pip.transform))
                        return level;
                }
            }

            return null;
        }

        static bool IsPointedAt(RectTransform pip)
        {
            if (Controls.IsUsingKeys)
                return EventSystem.current != null &&
                       EventSystem.current.currentSelectedGameObject == pip.gameObject;

            return Pointer.current != null && RectTransformUtility.RectangleContainsScreenPoint(
                pip, Pointer.current.position.ReadValue());
        }

        static bool TryOpen(Level level, string sceneBefore)
        {
            bool isOpen = (level.isOptional || IsUnlocked(sceneBefore)) && IsInTheBuild(level);

            level.pip.interactable = isOpen;

            if (level.lockedLook != null)
                level.lockedLook.SetActive(!isOpen);

            return isOpen;
        }

        static bool IsUnlocked(string sceneBefore) =>
            Cheats.IsActive || sceneBefore == null || Progress.HasCompletedLevel(sceneBefore);

        static bool IsInTheBuild(Level level)
        {
            bool isBuilt = Application.CanStreamedLevelBeLoaded(level.sceneName);

            if (!isBuilt)
                Debug.LogWarning($"The '{level.sceneName}' scene is not in File > Build Settings, " +
                                 "so its pip stays locked.");

            return isBuilt;
        }

        [Serializable]
        public class World
        {
            [Tooltip("This world's levels, in the order they are played.")]
            public Level[] levels = new Level[0];
        }

        [Serializable]
        public class Level
        {
            [Tooltip("The scene this pip loads. It has to be in File > Build Settings.")]
            public string sceneName;

            [Tooltip("The button on the map that loads it.")]
            public Button pip;

            [Tooltip("Child shown while this level is locked. Empty for none.")]
            public GameObject lockedLook;

            [Tooltip("Child shown once everything in this level has been found. Empty for none.")]
            public GameObject everythingFoundLook;

            [Tooltip("An extra level, like the tutorial: always open, not needed for the next, " +
                     "left off the line.")]
            public bool isOptional;

            [Tooltip("Game Text key for the name in the findings panel. Empty shows 'Level' and " +
                     "its number.")]
            public string titleKey;
        }
    }
}
