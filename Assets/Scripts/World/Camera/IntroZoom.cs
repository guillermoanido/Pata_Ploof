using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Camera))]
    public class IntroZoom : MonoBehaviour
    {
        [Tooltip("How close the camera starts when the level begins, as a camera Size. 5.625 is " +
                 "what the Pixel Perfect Camera shows in every other level on a 1080p screen. " +
                 "It then eases out to the size this camera's own Pixel Perfect Camera asks for, " +
                 "so that component still decides where the level ends up - give it a bigger " +
                 "Reference Resolution for a wider view. Pixels are only whole-sized again once " +
                 "the pull back is over.")]
        [Min(0.1f)] public float startSize = 5.625f;

        [Tooltip("Seconds the camera holds the start size before it begins to pull back.")]
        [Min(0f)] public float holdSeconds = 0.3f;

        [Tooltip("Seconds the pull back takes. It eases in and out, so it never jolts.")]
        [Min(0f)] public float zoomSeconds = 1.5f;

        Camera view;
        PixelPerfectCamera pixelPerfect;
        float endSize;
        float elapsed;

        void Awake()
        {
            view = GetComponent<Camera>();
            pixelPerfect = GetComponent<PixelPerfectCamera>();
        }

        void Start()
        {
            endSize = view.orthographicSize;

            if (pixelPerfect != null)
            {
                endSize = pixelPerfect.orthographicSize;
                pixelPerfect.enabled = false;
            }

            view.orthographicSize = startSize;
        }

        void Update()
        {
            elapsed += Time.deltaTime;

            float progress = zoomSeconds <= 0f ? 1f : Mathf.Clamp01((elapsed - holdSeconds) / zoomSeconds);
            view.orthographicSize = Mathf.Lerp(startSize, endSize, Mathf.SmoothStep(0f, 1f, progress));

            if (progress >= 1f)
                HandBackToPixelPerfect();
        }

        void HandBackToPixelPerfect()
        {
            if (pixelPerfect != null)
                pixelPerfect.enabled = true;

            enabled = false;
        }
    }
}
