using System.Collections.Generic;
using FallingWizard.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.UI
{
    public class FontSwitcher : MonoBehaviour
    {
        const string ObjectName = "Font Switcher";

        static readonly Dictionary<TMP_Text, Authored> AuthoredLooks = new Dictionary<TMP_Text, Authored>();
        static readonly List<TMP_Text> Waiting = new List<TMP_Text>();
        static readonly List<TMP_Text> Gone = new List<TMP_Text>();

        static FontSwitcher instance;
        static GameFonts fonts;

        static TMP_FontAsset Chosen =>
            fonts == null ? null : GameSettings.UsesPixelFont ? fonts.PixelFont : fonts.PlainFont;

        void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            GameSettings.FontChanged += RestyleEverything;
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
        }

        void LateUpdate()
        {
            foreach (TMP_Text text in Waiting)
                Restyle(text);

            Waiting.Clear();
        }

        void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            GameSettings.FontChanged -= RestyleEverything;
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
        }

        public static void Restyle(GameObject root)
        {
            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
                Restyle(text);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Install()
        {
            if (instance != null)
                return;

            fonts = Resources.Load<GameFonts>(GameFonts.ResourcePath);

            if (fonts == null)
                Debug.LogWarning($"No '{GameFonts.ResourcePath}' asset in a Resources folder; " +
                                 "the Pixel Font setting does nothing.");

            var holder = new GameObject(ObjectName, typeof(FontSwitcher));
            DontDestroyOnLoad(holder);
            instance = holder.GetComponent<FontSwitcher>();
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ForgetDestroyedTexts();
            RestyleEverything();
        }

        static void RestyleEverything()
        {
            foreach (TMP_Text text in FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                Restyle(text);
        }

        static void OnTextChanged(Object changed)
        {
            if (changed is TMP_Text text && Chosen != null && !IsStyled(text) && !Waiting.Contains(text))
                Waiting.Add(text);
        }

        static bool IsStyled(TMP_Text text) =>
            text.font == Chosen && AuthoredLooks.TryGetValue(text, out Authored look) &&
            look.IsStyledAs(Chosen, TextSizeFor(text));

        static float TextSizeFor(TMP_Text text) =>
            text is TextMeshProUGUI ? GameSettings.TextSize : GameSettings.NormalTextSize;

        static void Restyle(TMP_Text text)
        {
            TMP_FontAsset chosen = Chosen;

            if (text == null || chosen == null || IsStyled(text))
                return;

            Remember(text).StyleAs(text, chosen, TextSizeFor(text));
        }

        static Authored Remember(TMP_Text text)
        {
            if (AuthoredLooks.TryGetValue(text, out Authored look))
                return look;

            look = new Authored(text);
            AuthoredLooks[text] = look;
            return look;
        }

        static float CapHeightOf(TMP_FontAsset font)
        {
            if (font == null || font.faceInfo.pointSize <= 0f)
                return 1f;

            float capLine = font.faceInfo.capLine > 0f ? font.faceInfo.capLine : font.faceInfo.ascentLine;
            return capLine / font.faceInfo.pointSize * font.faceInfo.scale;
        }

        static void ForgetDestroyedTexts()
        {
            Gone.Clear();

            foreach (TMP_Text text in AuthoredLooks.Keys)
                if (text == null)
                    Gone.Add(text);

            foreach (TMP_Text text in Gone)
                AuthoredLooks.Remove(text);
        }

        class Authored
        {
            readonly TMP_FontAsset font;
            readonly Material material;
            readonly bool isAutoSized;
            readonly float size;
            readonly float sizeMin;
            readonly float sizeMax;

            TMP_FontAsset styledFont;
            float styledSize = GameSettings.NormalTextSize;

            public Authored(TMP_Text text)
            {
                font = text.font;
                material = text.fontSharedMaterial;
                isAutoSized = text.enableAutoSizing;
                size = text.fontSize;
                sizeMin = text.fontSizeMin;
                sizeMax = text.fontSizeMax;
                styledFont = text.font;
            }

            public bool IsStyledAs(TMP_FontAsset chosen, float textSize) =>
                styledFont == chosen && Mathf.Approximately(styledSize, textSize);

            public void StyleAs(TMP_Text text, TMP_FontAsset chosen, float textSize)
            {
                bool isAuthoredFont = font == chosen;
                float fit = isAuthoredFont ? 1f : CapHeightOf(font) / CapHeightOf(chosen);

                text.font = chosen;
                text.fontSharedMaterial = isAuthoredFont ? material : chosen.material;
                text.fontSize = size * fit * textSize;
                text.enableAutoSizing = isAutoSized || textSize > GameSettings.NormalTextSize;
                text.fontSizeMin = (isAutoSized ? sizeMin : size) * fit;
                text.fontSizeMax = (isAutoSized ? sizeMax : size) * fit * textSize;

                styledFont = chosen;
                styledSize = textSize;
            }
        }
    }
}
