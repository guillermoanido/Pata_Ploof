using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class TripHazard : Hazard
    {
        const float TripCooldown = 1f;

        const float ReversalKick = 4f;

        const float OffCentre = 0.05f;

        const int Leftward = -1;
        const int Rightward = 1;

        [Header("Trip")]
        [Tooltip("Which way it trips the wizard; Way It Faces reads the prefab's flip.")]
        [SerializeField] Aim aim = Aim.WayTheyRun;

        [Tooltip("Shove along the aim on top of the trip, in boxes per second; 0 is a plain " +
                 "trip.")]
        [Min(0f)] [SerializeField] float extraKick = 0f;

        [Tooltip("Upward speed the wizard leaves with, in boxes per second, even when falling " +
                 "onto it.")]
        [Min(0f)] [SerializeField] float extraLift = 0f;

        [Tooltip("Landing on it forgives the fall above it, so it causes no fall damage.")]
        [SerializeField] bool breaksFalls = false;

        protected override void Reset()
        {
            base.Reset();

            minimumSpeed = RunningOnly;
            rearmDelay = TripCooldown;
        }

        protected override void Affect(PlayerLogic wizard)
        {
            if (breaksFalls)
                wizard.RestartFall();

            int way = ChooseTheWay(wizard);

            if (wizard.TryTrip(way))
                KickOnward(wizard, way);
            else if (wizard.State == PlayerState.Ragdoll)
                CatchTheTumble(wizard, way);
        }

        int ChooseTheWay(PlayerLogic wizard)
        {
            switch (aim)
            {
                case Aim.Left:
                    return Leftward;
                case Aim.Right:
                    return Rightward;
                case Aim.WayItFaces:
                    return FindTheWayItFaces();
                default:
                    return wizard.movement.TravelDirection;
            }
        }

        int FindTheWayItFaces()
        {
            var hitbox = GetComponent<Collider2D>();

            if (hitbox != null && Mathf.Abs(hitbox.offset.x) > OffCentre)
                return hitbox.offset.x < 0f ? Leftward : Rightward;

            return IsMirrored() ? Leftward : Rightward;
        }

        bool IsMirrored()
        {
            if (transform.lossyScale.x < 0f)
                return true;

            foreach (Transform child in transform)
                if (child.localScale.x < 0f)
                    return true;

            return false;
        }

        void KickOnward(PlayerLogic wizard, int way)
        {
            if (extraKick > 0f)
                wizard.Shove(new Vector2(way * extraKick, 0f), 0f);

            wizard.Lift(extraLift);
        }

        void CatchTheTumble(PlayerLogic wizard, int way)
        {
            if (aim != Aim.WayTheyRun)
                TurnTheTumbleAround(wizard, way);

            wizard.Lift(extraLift);
        }

        void TurnTheTumbleAround(PlayerLogic wizard, int way)
        {
            float carried = wizard.movement.Velocity.x;
            float target = way * Mathf.Max(extraKick, ReversalKick);

            wizard.Shove(new Vector2(target - carried, 0f), 0f);
        }

        public enum Aim
        {
            WayTheyRun,
            Left,
            Right,
            WayItFaces,
        }
    }
}
