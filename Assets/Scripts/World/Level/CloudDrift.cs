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
        [Tooltip("How fast every cloud under this object drifts sideways, in boxes per second. " +
                 "Negative drifts left. Give far layers a slower speed than near ones and the " +
                 "sky looks deep.")]
        public float speed = 0.25f;

        [Tooltip("How wide the loop is, in boxes, centred on this object. A cloud that drifts " +
                 "out of one side comes back in on the other, so keep it wider than anything " +
                 "the camera can see, or you will see clouds pop across. Select this object to " +
                 "see the two edges as yellow lines in the Scene view.")]
        [Min(1f)] public float loopWidth = 150f;

        [Header("Parallax")]
        [Tooltip("How much this layer travels along with the camera: X sideways, Y up and down. " +
                 "0 keeps it still, like the level itself; 1 glues it to the camera, like " +
                 "something infinitely far away. Far layers want more than near ones. The layer " +
                 "sits exactly where you placed it whenever the camera is centred on this " +
                 "object, and the further the camera goes from there, the less of the layer it " +
                 "passes: a camera that falls 80 boxes only passes 80 x (1 - Y) boxes of it. " +
                 "Works on its own too, with a Speed of 0, on a single picture such as the Sky.")]
        public Vector2 parallax = Vector2.zero;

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
