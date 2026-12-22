using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    public class WorldCheckpoint : Item
    {
        [Header("Look")]
        [Tooltip("A child shown until the wizard touches this.")]
        public GameObject unlitLook;

        [Tooltip("A child shown once the wizard touches this.")]
        public GameObject litLook;

        [Header("Coming Back")]
        [Tooltip("Where the wizard stands after picking 'Last lantern'; empty uses this object's position.")]
        public Transform wizardSpot;

        Vector2 Spot => wizardSpot != null ? wizardSpot.position : transform.position;

        void Awake() => ShowTheRightLook(false);

        protected override void OnPlayerEntered(PlayerCharacter wizard)
        {
            if (!wizard.Logic.health.IsAlive)
                return;

            Checkpoints.SaveAt(SceneManager.GetActiveScene().name, Spot);

            if (wizard.Books != null)
                wizard.Books.Deliver();

            ShowTheRightLook(true);
        }

        void ShowTheRightLook(bool isLit)
        {
            ShowLook(unlitLook, !isLit);
            ShowLook(litLook, isLit);
        }
    }
}
