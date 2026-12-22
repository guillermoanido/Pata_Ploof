using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FallingWizard.UI
{
    public class QuickReset : MonoBehaviour
    {
        const string ActionName = "Reset";

        [Tooltip("Seconds the reset button must be held to restart the level.")]
        [Min(0.1f)] [SerializeField] float holdSeconds = 0.8f;

        [Header("Rig")]
        [Tooltip("The whole sign, hidden while there is no living wizard.")]
        [SerializeField] GameObject sign;

        [Tooltip("The bar, shown only while the button is held.")]
        [SerializeField] GameObject holdingLook;

        [Tooltip("A Filled Image with a sprite that fills up as the button is held.")]
        [SerializeField] Image fill;

        InputAction button;
        bool isHolding;
        float secondsHeld;

        void Awake() => button = Core.Controls.Player(ActionName);

        void Update()
        {
            bool isAlive = IsWizardAlive();

            TrackTheButton(isAlive && !Game.IsPaused && !Ui.IsModalOpen);
            ShowTheHold(isAlive);

            if (secondsHeld >= holdSeconds)
                StartOver();
        }

        static bool IsWizardAlive()
        {
            PlayerCharacter wizard = PlayerCharacter.Instance;
            return wizard != null && wizard.Logic.health.IsAlive;
        }

        void TrackTheButton(bool isAllowed)
        {
            if (!isAllowed || button == null || !button.IsPressed())
            {
                LetGo();
                return;
            }

            if (button.WasPressedThisFrame())
                isHolding = true;

            if (isHolding)
                secondsHeld += Time.deltaTime;
        }

        void ShowTheHold(bool isAlive)
        {
            if (sign != null)
                sign.SetActive(isAlive);

            if (holdingLook != null)
                holdingLook.SetActive(isHolding);

            if (fill != null)
                fill.fillAmount = secondsHeld / holdSeconds;
        }

        void StartOver()
        {
            LetGo();
            enabled = false;
            Game.RestartLevel();
        }

        void LetGo()
        {
            isHolding = false;
            secondsHeld = 0f;
        }
    }
}
