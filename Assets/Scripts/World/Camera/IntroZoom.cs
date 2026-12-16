using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Camera), typeof(PixelPerfectCamera))]
    public class IntroZoom : MonoBehaviour
    {
        const float Half = 0.5f;

        [Tooltip("How close the camera starts when the level begins, written like the Reference " +
                 "Resolution on the Pixel Perfect Camera beside this: the art pixels on screen. " +
                 "640 x 360 is the usual close-up, the one every other level uses. It then eases " +
                 "out to the Reference Resolution of that Pixel Perfect Camera, so that is still " +
                 "where the level ends up.")]
        public Vector2Int startView = new Vector2Int(640, 360);

        [Tooltip("Seconds the camera holds the start view before it begins to pull back.")]
        [Min(0f)] public float holdSeconds = 0.3f;

        [Tooltip("Seconds the pull back takes. It eases in and out, so it never jolts.")]
        [Min(0f)] public float zoomSeconds = 1.5f;

        Camera view;
        PixelPerfectCamera pixelPerfect;
        float elapsed;

        void OnValidate()
        {
            startView = Vector2Int.Max(startView, Vector2Int.one);
        }

        void Awake()
        {
            view = GetComponent<Camera>();
            pixelPerfect = GetComponent<PixelPerfectCamera>();
            pixelPerfect.enabled = false;
            view.orthographicSize = FindWholeZoomSize(startView);
        }

        void Update()
        {
            elapsed += Time.deltaTime;

            float progress = zoomSeconds <= 0f ? 1f : Mathf.Clamp01((elapsed - holdSeconds) / zoomSeconds);
            ShowZoom(Mathf.SmoothStep(0f, 1f, progress));

            if (progress >= 1f)
                HandOver();
        }

        void ShowZoom(float pulledBack)
        {
            var endView = new Vector2Int(pixelPerfect.refResolutionX, pixelPerfect.refResolutionY);

            view.orthographicSize = Mathf.Lerp(FindWholeZoomSize(startView),
                FindWholeZoomSize(endView), pulledBack);
        }

        float FindWholeZoomSize(Vector2Int reference)
        {
            int zoom = Mathf.Min(view.pixelWidth / reference.x, view.pixelHeight / reference.y);
            return view.pixelHeight * Half / (Mathf.Max(zoom, 1) * pixelPerfect.assetsPPU);
        }

        void HandOver()
        {
            pixelPerfect.enabled = true;
            enabled = false;
        }
    }
}
