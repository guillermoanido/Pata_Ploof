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
        [Tooltip("The worlds from the top of the tower down; each level opens after the one before.")]
        [SerializeField] World[] worlds = new World[0];

        [Header("Skill Screen")]
        [Tooltip("The skill screen opens before levels only once this level is done; empty always.")]
        [SerializeField] string skillsAfterLevel = Game.FirstLevelScene;

        [Header("Dotted Line")]
        [Tooltip("One dot of the line, a switched-off child of the map; empty draws no line.")]
        [SerializeField] RectTransform dot;

        [Tooltip("Distance between dots, in canvas pixels.")]
        [Min(1f)] [SerializeField] float dotSpacing = 15f;

        [Header("Travelling")]
        [Tooltip("One dot of the journey drawn to the picked level before it loads; empty loads at once.")]
        [SerializeField] RectTransform travelDot;

        [Tooltip("Seconds between one travel dot and the next.")]
        [Min(0f)] [SerializeField] float secondsPerDot = 0.03f;

        [Header("What Is Left To Find")]
        [Tooltip("Panel showing what was found in the highlighted level; empty for none.")]
        [SerializeField] LevelFindings findings;

        bool isTravelling;
        LevelCatalogue catalogue;
        Level shown;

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
                foreach (Level level in world.Levels)
                {
                    if (!level.IsOptional)
                        stops.Add(level.Spot);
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
                foreach (Level level in world.Levels)
                    level.Pip.onClick.AddListener(() => StartTravellingTo(level));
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
            string scene = level.SceneName;

            if (!AreSkillsOpen || SkillScreen.Open(() => Game.LoadLevel(scene)) == null)
                Game.LoadLevel(scene);
        }

        IEnumerator TravelTo(Level level)
        {
            List<RectTransform> stops = StopsInOrder();
            int destination = stops.IndexOf(level.Spot);
            var wait = new WaitForSeconds(secondsPerDot);

            for (int i = 1; i <= destination; i++)
            {
                foreach (Vector3 spot in SpotsBetween(stops[i - 1], stops[i]))
                {
                    PlaceCopyOf(travelDot, spot);
                    yield return wait;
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
                foreach (Level level in world.Levels)
                {
                    if (level.TryOpen(sceneBefore))
                        deepestOpen = level;

                    if (!level.IsOptional)
                        sceneBefore = level.SceneName;
                }
            }

            Controls.Focus(deepestOpen != null ? deepestOpen.Pip.gameObject : null);
            MarkTheFinishedLevels();
            ShowFindingsOf(shown ?? deepestOpen);
        }

        void MarkTheFinishedLevels()
        {
            foreach (World world in worlds)
            {
                foreach (Level level in world.Levels)
                {
                    LevelCatalogue.Level contents = ContentsOf(level);

                    level.MarkFinished(contents != null && contents.IsEverythingFound);
                }
            }
        }

        LevelCatalogue.Level ContentsOf(Level level) =>
            catalogue != null ? catalogue.Find(level.SceneName) : null;

        void ShowFindingsOf(Level level)
        {
            if (findings == null || level == null)
                return;

            shown = level;
            findings.Show(level.Title, ContentsOf(level), level.IsOpen);
        }

        Level FindLevelPointedAt()
        {
            foreach (World world in worlds)
            {
                foreach (Level level in world.Levels)
                {
                    if (IsPointedAt(level.Spot))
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

        [Serializable]
        public class World
        {
            [Tooltip("This world's levels, in the order they are played.")]
            [SerializeField] Level[] levels = new Level[0];

            public Level[] Levels => levels;
        }

        [Serializable]
        public class Level
        {
            [Tooltip("The scene this pip loads; it has to be in File > Build Settings.")]
            [SerializeField] string sceneName;

            [Tooltip("An extra level, like the tutorial: always open, not needed, off the line.")]
            [SerializeField] bool isOptional;

            [Tooltip("Game Text key for the name in the findings panel; empty shows 'Level' and a number.")]
            [SerializeField] string titleKey;

            [Tooltip("The button on the map that loads it.")]
            [SerializeField] Button pip;

            [Tooltip("Child shown while this level is locked; empty for none.")]
            [SerializeField] GameObject lockedLook;

            [Tooltip("Child shown once everything in this level has been found; empty for none.")]
            [SerializeField] GameObject everythingFoundLook;

            public string SceneName => sceneName;

            public bool IsOptional => isOptional;

            public Button Pip => pip;

            public RectTransform Spot => (RectTransform)pip.transform;

            public bool IsOpen => pip.interactable;

            public string Title =>
                string.IsNullOrEmpty(titleKey)
                    ? Loc.Format(Loc.Keys.LevelsFindings, pip.GetComponentInChildren<TMP_Text>().text)
                    : Loc.Get(titleKey);

            public bool TryOpen(string sceneBefore)
            {
                bool isOpen = (isOptional || IsUnlocked(sceneBefore)) && IsInTheBuild();

                pip.interactable = isOpen;

                if (lockedLook != null)
                    lockedLook.SetActive(!isOpen);

                return isOpen;
            }

            public void MarkFinished(bool isEverythingFound)
            {
                if (everythingFoundLook != null)
                    everythingFoundLook.SetActive(IsOpen && isEverythingFound);
            }

            static bool IsUnlocked(string sceneBefore) =>
                Cheats.IsActive || sceneBefore == null || Progress.HasCompletedLevel(sceneBefore);

            bool IsInTheBuild()
            {
                bool isBuilt = Application.CanStreamedLevelBeLoaded(sceneName);

                if (!isBuilt)
                    Debug.LogWarning($"The '{sceneName}' scene is not in File > Build Settings, " +
                                     "so its pip stays locked.");

                return isBuilt;
            }
        }
    }
}
