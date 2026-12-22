using FallingWizard.Core;
using UnityEngine;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    [RequireComponent(typeof(RectTransform))]
    public class GrowWithText : MonoBehaviour
    {
        const float ScreenMargin = 16f;

        [Tooltip("How much this box grows with the Text Size setting: 1 as much as the text, 0 not at all.")]
        [Range(0f, 1f)] [SerializeField] float share = 0.5f;

        RectTransform screen;
        Vector2 grewForScreen;
        Vector3 restScale;
        bool hasRestScale;
        bool isGrowthDue;

        RectTransform ScreenArea => screen != null ? screen : screen = FindScreen();

        Vector2 ScreenSize => ScreenArea != null ? ScreenArea.rect.size : Vector2.zero;

        void OnEnable()
        {
            GameSettings.FontChanged += AskToGrow;
            AskToGrow();
        }

        void LateUpdate()
        {
            if (isGrowthDue || ScreenSize != grewForScreen)
                Grow();
        }

        void OnDisable() => GameSettings.FontChanged -= AskToGrow;

        void OnRectTransformDimensionsChange() => AskToGrow();

        void AskToGrow() => isGrowthDue = true;

        void Grow()
        {
            isGrowthDue = false;
            grewForScreen = ScreenSize;
            RememberRestScale();

            if (ScreenArea != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(ScreenArea);

            float wanted = 1f + (GameSettings.TextSize - GameSettings.NormalTextSize) * share;
            float scale = Mathf.Max(1f, Mathf.Min(wanted, FindLargestThatFits()));

            transform.localScale = new Vector3(restScale.x * scale, restScale.y * scale, restScale.z);
        }

        void RememberRestScale()
        {
            if (hasRestScale)
                return;

            restScale = transform.localScale;
            hasRestScale = true;
        }

        float FindLargestThatFits()
        {
            var own = (RectTransform)transform;

            if (ScreenArea == null || own.parent == null)
                return float.MaxValue;

            Rect room = ScreenArea.rect;
            Rect box = own.rect;
            Vector2 pivot = ScreenArea.InverseTransformPoint(own.position);
            float unit = own.parent.lossyScale.x / ScreenArea.lossyScale.x * restScale.x;

            float fit = Reach(pivot.x - room.xMin - ScreenMargin, -box.xMin * unit);
            fit = Mathf.Min(fit, Reach(room.xMax - ScreenMargin - pivot.x, box.xMax * unit));
            fit = Mathf.Min(fit, Reach(pivot.y - room.yMin - ScreenMargin, -box.yMin * unit));
            return Mathf.Min(fit, Reach(room.yMax - ScreenMargin - pivot.y, box.yMax * unit));
        }

        RectTransform FindScreen()
        {
            Canvas canvas = GetComponentInParent<Canvas>(true);
            return canvas != null ? (RectTransform)canvas.rootCanvas.transform : null;
        }

        static float Reach(float room, float extent) =>
            extent > Mathf.Epsilon ? room / extent : float.MaxValue;
    }
}
