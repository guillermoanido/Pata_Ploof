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

        void Awake() => ShowTheRightLook(false);

        protected override void OnPlayerEntered(PlayerCharacter wizard)
        {
            if (!wizard.Logic.health.IsAlive)
                return;

            string letters = Checkpoints.Save(SceneManager.GetActiveScene().name);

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
