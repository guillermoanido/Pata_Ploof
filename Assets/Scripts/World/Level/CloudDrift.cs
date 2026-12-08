using UnityEngine;

namespace FallingWizard.World
{
    public class CloudDrift : MonoBehaviour
    {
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

        void Update()
        {
            float step = speed * Time.deltaTime;

            foreach (Transform cloud in transform)
                Drift(cloud, step);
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
