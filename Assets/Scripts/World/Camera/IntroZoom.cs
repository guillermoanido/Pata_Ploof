using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Camera), typeof(PixelPerfectCamera))]
    public class IntroZoom : MonoBehaviour
    {
        const float Half = 0.5f;

        [Header("Zoom")]
        [Tooltip("How close the camera starts, in art pixels on screen like the Pixel Perfect " +
                 "Camera's Reference Resolution it eases out to.")]
        [SerializeField] Vector2Int startView = new Vector2Int(640, 360);

        [Tooltip("Seconds the camera holds the start view before it begins to pull back.")]
        [Min(0f)] [SerializeField] float holdSeconds = 0.3f;

        [Tooltip("Seconds the pull back takes, easing in and out so it never jolts.")]
        [Min(0f)] [SerializeField] float zoomSeconds = 1.5f;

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
