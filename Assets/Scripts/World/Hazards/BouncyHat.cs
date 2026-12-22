using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class BouncyHat : Hazard
    {
        const float BounceCooldown = 0.25f;

        const bool IsRestartingTheFall = true;

        [Header("Bounce")]
        [Tooltip("How high the bounce throws the wizard, in boxes.")]
        [Min(0f)] [SerializeField] float bounceHeight = 3f;

        [Tooltip("Sideways push as they launch, in boxes per second, onward the way they were " +
                 "going.")]
        [SerializeField] float shove = 2f;

        [Tooltip("Sends the wizard tumbling as well as up.")]
        [SerializeField] bool ragdolls = true;

        [Tooltip("A falling wizard bounces back to the height they fell from; off always " +
                 "bounces Bounce Height.")]
        [SerializeField] bool keepsTheFall = true;

        protected override void Reset()
        {
            base.Reset();

            rearmDelay = BounceCooldown;
            damage = 0;
        }

        protected override void Affect(PlayerLogic wizard)
        {
            int onward = wizard.movement.TravelDirection;

            if (ragdolls)
                wizard.TryTrip();

            wizard.TryBounce(bounceHeight, onward * shove, IsRestartingTheFall, keepsTheFall);
        }
    }
}
