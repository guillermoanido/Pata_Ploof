using FallingWizard.Core;
using FallingWizard.Player;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    public class WorldCheckpoint : Item
    {
        [Header("Look")]
        [Tooltip("A child shown until the wizard touches this, and hidden after.")]
        public GameObject unlitLook;

        [Tooltip("A child shown once the wizard touches this, for as long as the level is open. " +
                 "The code is inside it, so it shows and hides with it.")]
        public GameObject litLook;

        [Tooltip("The text the game writes the code's letters into. The code is shown nowhere " +
                 "else: remembering it is up to the player.")]
        public TMP_Text code;

        [Header("Coming Back")]
        [Tooltip("Where the wizard stands when a death brings them back here: a child of this " +
                 "object, to move as you like. With a spot, dying after touching this no longer " +
                 "wipes the run: the wizard comes back here with everything as it was at the " +
                 "touch. Leave it empty and this only gives a code, and death wipes the run.")]
        public Transform wizardSpot;

        void Awake() => ShowTheRightLook(false);

        protected override void OnPlayerEntered(PlayerCharacter wizard)
        {
            if (!wizard.Logic.health.IsAlive)
                return;

            string level = SceneManager.GetActiveScene().name;
            string letters = wizardSpot != null
                ? Checkpoints.SaveAt(level, wizardSpot.position)
                : Checkpoints.Save(level);

            if (code != null)
                code.text = letters;

            ShowTheRightLook(true);
        }

        void ShowTheRightLook(bool isLit)
        {
            ShowLook(unlitLook, !isLit);
            ShowLook(litLook, isLit);
        }
    }
}
