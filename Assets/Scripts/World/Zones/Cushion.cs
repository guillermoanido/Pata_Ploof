using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class Cushion : Zone
    {
        [Header("Cushion")]
        [Tooltip("A wizard landing faster than this, in boxes per second, puffs the dust, and a " +
                 "stopped tumble always does.")]
        [Min(0f)] [SerializeField] float puffSpeed = 2f;

        [Header("Look")]
        [Tooltip("Child switched on for Dust Seconds each time it catches the wizard; empty for " +
                 "none.")]
        [SerializeField] GameObject dustLook;

        [Tooltip("How long the Dust Look shows after each catch, in seconds.")]
        [Min(0f)] [SerializeField] float dustSeconds = 0.6f;

        protected override void Reset()
        {
            base.Reset();
            affectsRagdolled = true;
        }

        void Awake() => Looks.Show(dustLook, false);

        protected override void OnPlayerEntered(PlayerCharacter wizard) => Catch(wizard, true);

        protected override void OnPlayerInside(PlayerCharacter wizard, float fixedDeltaTime) =>
            Catch(wizard, false);

        void Catch(PlayerCharacter wizard, bool isArriving)
        {
            PlayerLogic logic = wizard.Logic;

            if (!CanAffect(wizard) || !IsFallingIn(logic))
                return;

            bool isDroppingIn = isArriving && -logic.movement.Velocity.y > puffSpeed;

            logic.RestartFall();

            if (logic.TryEndTumble() || isDroppingIn)
                PuffDust();
        }

        static bool IsFallingIn(PlayerLogic logic) =>
            !logic.movement.IsGrounded && logic.movement.Velocity.y <= 0f;

        void PuffDust()
        {
            if (dustLook == null)
                return;

            CancelInvoke(nameof(SettleDust));
            dustLook.SetActive(false);
            dustLook.SetActive(true);
            Invoke(nameof(SettleDust), dustSeconds);
        }

        void SettleDust() => Looks.Show(dustLook, false);
    }
}
