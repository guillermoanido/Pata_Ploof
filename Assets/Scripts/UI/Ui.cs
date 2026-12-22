using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public static class Ui
    {
        const string EventSystemName = "Event System";

        public static bool IsModalOpen { get; private set; }

        public static void ClaimScreen() => IsModalOpen = true;

        public static void ReleaseScreen() => IsModalOpen = false;

        public static T OpenScreen<T>(string prefabName) where T : Component
        {
            var prefab = Resources.Load<T>(prefabName);

            if (prefab == null)
            {
                Debug.LogError($"No '{prefabName}' prefab in a Resources folder.");
                return null;
            }

            EnsureEventSystem();

            T screen = Object.Instantiate(prefab);
            FontSwitcher.Restyle(screen.gameObject);
            return screen;
        }

        public static GameObject CopyOf(GameObject template)
        {
            GameObject copy = Object.Instantiate(template, template.transform.parent);
            copy.transform.SetSiblingIndex(template.transform.GetSiblingIndex());
            copy.SetActive(true);
            return copy;
        }

        public static T SameChildIn<T>(GameObject copy, GameObject template, T part)
            where T : Component
        {
            if (part == null)
                return null;

            if (part.gameObject == template)
                return copy.GetComponent<T>();

            Transform match = copy.transform.Find(PathBetween(template.transform, part.transform));
            return match != null ? match.GetComponent<T>() : null;
        }

        public static void Retext(Button button, string text)
        {
            if (button == null)
                return;

            var label = button.GetComponentInChildren<TextMeshProUGUI>(true);

            if (label != null)
                label.text = text;
        }

        static string PathBetween(Transform root, Transform child)
        {
            string path = child.name;

            for (Transform step = child.parent; step != null && step != root; step = step.parent)
                path = step.name + "/" + path;

            return path;
        }

        static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
                return;

            var eventSystemObject = new GameObject(EventSystemName, typeof(EventSystem));
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
        }
    }

    [System.Serializable]
    public class BlipRow
    {
        [Tooltip("One blip with the empty art, copied once per blip where it sits.")]
        [SerializeField] GameObject template;

        [Tooltip("Child of the blip shown while it is filled.")]
        [SerializeField] GameObject filledLook;

        readonly List<GameObject> copies = new List<GameObject>();
        readonly List<GameObject> fills = new List<GameObject>();

        public void Show(int count, int filled)
        {
            if (template == null)
                return;

            template.SetActive(false);

            if (copies.Count != count)
                Rebuild(count);

            for (int i = 0; i < fills.Count; i++)
            {
                if (fills[i] != null)
                    fills[i].SetActive(i < filled);
            }
        }

        void Rebuild(int count)
        {
            foreach (GameObject copy in copies)
                Object.Destroy(copy);

            copies.Clear();
            fills.Clear();

            for (int i = 0; i < count; i++)
            {
                GameObject copy = Ui.CopyOf(template);
                copies.Add(copy);
                fills.Add(SameObjectIn(copy, template, filledLook));
            }
        }

        static GameObject SameObjectIn(GameObject copy, GameObject original, GameObject part)
        {
            if (part == null)
                return null;

            Transform match = Ui.SameChildIn(copy, original, part.transform);
            return match != null ? match.gameObject : null;
        }
    }

    [System.Serializable]
    public class DigitRow
    {
        const int NothingShownYet = -1;

        [Tooltip("One digit whose children are the faces 0 to 9 in order, copied once per digit.")]
        [SerializeField] GameObject template;

        readonly List<GameObject> copies = new List<GameObject>();

        int shown = NothingShownYet;

        public void Show(int number)
        {
            if (template == null || number == shown)
                return;

            shown = number;
            template.SetActive(false);

            string digits = Mathf.Max(0, number).ToString();

            if (copies.Count != digits.Length)
                Rebuild(digits.Length);

            for (int i = 0; i < digits.Length; i++)
                ShowFace(copies[i], digits[i] - '0');
        }

        void Rebuild(int count)
        {
            foreach (GameObject copy in copies)
                Object.Destroy(copy);

            copies.Clear();

            for (int i = 0; i < count; i++)
                copies.Add(Ui.CopyOf(template));
        }

        static void ShowFace(GameObject digit, int face)
        {
            Transform faces = digit.transform;

            for (int i = 0; i < faces.childCount; i++)
                faces.GetChild(i).gameObject.SetActive(i == face);
        }
    }
}
