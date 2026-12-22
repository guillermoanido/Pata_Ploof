using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace FallingWizard.World
{
    [DefaultExecutionOrder(RunAfterTheCamera)]
    public class CloudDrift : MonoBehaviour
    {
        const int RunAfterTheCamera = 100;
        const float Half = 0.5f;

        [Header("Drift")]
        [Tooltip("Sideways drift of every cloud under this object, in boxes per second; " +
                 "negative drifts left, and far layers want less than near ones.")]
        [SerializeField] float speed = 0.25f;

        [Tooltip("Width of the loop clouds wrap around, in boxes, centred here; keep it wider " +
                 "than the camera ever sees (select to see its yellow edges).")]
        [Min(1f)] [SerializeField] float loopWidth = 150f;

        [Header("Parallax")]
        [Tooltip("How much this layer travels with the camera on X and Y: 0 stays put like the " +
                 "level, 1 sticks to the camera like something infinitely far away.")]
        [SerializeField] Vector2 parallax = Vector2.zero;

        Transform view;
        PixelPerfectCamera pixelPerfect;
        Vector3 placedAt;

        bool HasParallax => view != null && parallax != Vector2.zero;

        void Start()
        {
            placedAt = transform.position;
            FindTheCamera();
        }

        void Update()
        {
            float step = speed * Time.deltaTime;

            foreach (Transform cloud in transform)
                Drift(cloud, step);
        }

        void LateUpdate()
        {
            if (HasParallax)
                transform.position = PlaceAlongWithTheCamera();
        }

        void FindTheCamera()
        {
            Camera main = Camera.main;

            if (main == null)
                return;

            view = main.transform;
            pixelPerfect = main.GetComponent<PixelPerfectCamera>();
        }

        Vector3 PlaceAlongWithTheCamera()
        {
            Vector3 camera = view.position;
            Vector3 wanted = placedAt + Vector3.Scale(parallax, camera - placedAt);
            Vector3 fromCamera = StayWholePixels(wanted - camera);

            return new Vector3(camera.x + fromCamera.x, camera.y + fromCamera.y, placedAt.z);
        }

        Vector3 StayWholePixels(Vector3 offset)
        {
            if (pixelPerfect == null || !pixelPerfect.enabled)
                return offset;

            return pixelPerfect.RoundToPixel(offset);
        }

        void Drift(Transform cloud, float step)
        {
            Vector3 position = cloud.localPosition;
            position.x = WrapIntoLoop(position.x + step);
            cloud.localPosition = position;
        }

        float WrapIntoLoop(float x)
        {
            float edge = loopWidth * Half;

            if (x > edge)
                return x - loopWidth;

            if (x < -edge)
                return x + loopWidth;

            return x;
        }

        void OnDrawGizmosSelected()
        {
            float edge = loopWidth * Half;
            float top = 0f;
            float bottom = 0f;

            foreach (Transform cloud in transform)
            {
                top = Mathf.Max(top, cloud.localPosition.y);
                bottom = Mathf.Min(bottom, cloud.localPosition.y);
            }

            Gizmos.color = Color.yellow;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawLine(new Vector3(-edge, top), new Vector3(-edge, bottom));
            Gizmos.DrawLine(new Vector3(edge, top), new Vector3(edge, bottom));
        }
    }
}
