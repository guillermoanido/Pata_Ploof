using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class SlipperyFloor : Zone
    {
        const int SkidMarks = 6;
        const int SkidRows = 2;
        const float SkidLengthOfZone = 0.3f;
        const float SkidLowRow = 0.25f;
        const float SkidHighRow = 0.6f;

        static readonly Color ZoneColour = new Color(0.6f, 0.9f, 1f, 0.35f);
        static readonly Color SkidColour = new Color(0.75f, 0.95f, 1f, 0.9f);

        [Header("Slippery")]
        [Tooltip("How much footing the floor gives back, from 0 to 1. 1 is a normal floor, 0.5 " +
                 "water, 0.15 ice; below 0.1 feels broken.")]
        [Range(0f, 1f)] public float grip = 0.15f;

        [Header("Editor")]
        [Tooltip("Draws the skid marks in the scene view without selecting the patch.")]
        public bool alwaysShowSkids = true;

        protected override void Reset()
        {
            base.Reset();
            affectsRagdolled = true;
        }

        protected override void OnPlayerEntered(PlayerCharacter wizard) => SlickenIfAffected(wizard);

        protected override void OnPlayerInside(PlayerCharacter wizard, float fixedDeltaTime) =>
            SlickenIfAffected(wizard);

        void SlickenIfAffected(PlayerCharacter wizard)
        {
            if (CanAffect(wizard))
                wizard.Logic.Slicken(grip);
        }

        void OnDrawGizmos()
        {
            if (alwaysShowSkids)
                DrawSkids(UnselectedGizmo);
        }

        void OnDrawGizmosSelected() => DrawSkids(SelectedGizmo);

        void DrawSkids(float strength)
        {
            var shape = GetComponent<BoxCollider2D>();

            if (shape == null)
                return;

            Bounds zone = shape.bounds;

            Gizmos.color = MakeFaded(ZoneColour, strength);
            Gizmos.DrawWireCube(zone.center, zone.size);

            float slide = 1f - Mathf.Clamp01(grip);

            if (slide <= Epsilon)
                return;

            DrawSkidMarks(zone, slide, strength);
        }

        static void DrawSkidMarks(Bounds zone, float slide, float strength)
        {
            float length = zone.size.x * SkidLengthOfZone * slide;
            float spacing = zone.size.x / (SkidMarks + 1);

            Gizmos.color = MakeFaded(SkidColour, strength);

            for (int i = 1; i <= SkidMarks; i++)
            {
                float lift = zone.size.y * (i % SkidRows == 0 ? SkidHighRow : SkidLowRow);

                var from = new Vector2(zone.min.x + spacing * i, zone.min.y + lift);
                Gizmos.DrawLine(from, from + Vector2.right * length);
            }
        }
    }
}
