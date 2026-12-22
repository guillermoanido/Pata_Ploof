using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    public class WorldCheckpoint : Item
    {
        [Header("Look")]
        [Tooltip("Child shown until the wizard touches this.")]
        [SerializeField] GameObject unlitLook;

        [Tooltip("Child shown once the wizard touches this.")]
        [SerializeField] GameObject litLook;

        [Header("Coming Back")]
        [Tooltip("Where the wizard stands after picking 'Last lantern'; empty uses this " +
                 "object's position.")]
        [SerializeField] Transform wizardSpot;

        [Header("Events")]
        [Tooltip("Runs the first time the wizard lights this, for a sound or a glow.")]
        [SerializeField] UnityEvent onLit = new UnityEvent();

        bool hasBeenLit;

        Vector2 Spot => wizardSpot != null ? wizardSpot.position : transform.position;

        void Awake() => ShowTheRightLook(false);

        protected override void OnPlayerEntered(PlayerCharacter wizard)
        {
            if (!wizard.Logic.health.IsAlive)
                return;

            Checkpoints.SaveAt(SceneManager.GetActiveScene().name, Spot);

            if (wizard.Books != null)
                wizard.Books.Deliver();

            LightUp();
        }

        void ShowTheRightLook(bool isLit)
        {
            Looks.Show(unlitLook, !isLit);
            Looks.Show(litLook, isLit);
        }

        void LightUp()
        {
            if (!hasBeenLit)
                onLit.Invoke();

            hasBeenLit = true;
            ShowTheRightLook(true);
        }
    }
}
