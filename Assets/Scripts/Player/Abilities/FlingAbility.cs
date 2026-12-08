using FallingWizard.UI;
using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Fling", fileName = "Fling")]
    public class FlingAbility : Ability
    {
        const float StickDeadzone = 0.2f;

        const float SteepestAim = 45f;

        const float HalfTurn = 180f;

        [Header("Aim")]
        [Tooltip("Where the arrow points when you start holding, in degrees above level. " +
                 "Holding up or down turns it from here.")]
        [Range(-SteepestAim, SteepestAim)] public float startAngle = 20f;

        [Tooltip("Lowest the arrow can point, in degrees. Below 0 points down; set it to 0 so " +
                 "the wizard is never thrown downward.")]
        [Range(-SteepestAim, SteepestAim)] public float lowestAngle = -45f;

        [Tooltip("Highest the arrow can point, in degrees. It stops at 45 so a fling is a throw " +
                 "across, never a jump.")]
        [Range(-SteepestAim, SteepestAim)] public float highestAngle = 45f;

        [Tooltip("How fast holding up or down turns the arrow, in degrees per second.")]
        [Min(0f)] public float aimSpeed = 90f;

        [Tooltip("How fast the arrow swings toward the direction you hold while you aim in " +
                 "mid-air, in degrees per second. In the air it goes all the way round, so the " +
                 "wizard can be thrown any way, even straight down.")]
        [Min(0f)] public float airAimSpeed = 360f;

        [Header("Ranks")]
        [Tooltip("One block per rank. Element 0 is what learning it gives you.")]
        public Tier[] tiers = { new Tier() };

        public override bool CanCast(PlayerLogic wizard) => IsFreeToFling(wizard);

        public override bool IsCountedCast(PlayerLogic wizard) => !IsStanding(wizard);

        public override int UsesPerLevelAt(int rank) =>
            TierAt(tiers, rank).canFlingWhileTumbling ? base.UsesPerLevelAt(rank) : 0;

        public override string WhyNot(PlayerLogic wizard)
        {
            if (IsFreeToFling(wizard))
                return null;

            if (wizard.IsDiving)
                return "you are diving";

            if (wizard.CanBeFlung && PickTier(tiers, wizard).canFlingWhileTumbling)
                return "you have no mid-air flings left in this level";

            if (wizard.State == PlayerState.Ragdoll)
                return "you are tumbling, and flinging in mid-air only comes at the last rank";

            return wizard.State == PlayerState.Normal
                ? "you are in the air, and flinging in mid-air only comes at the last rank"
                : $"you are {wizard.State}";
        }

        public override void ModifyStats(PlayerLogic wizard, PlayerLogic.Modifiers stats)
        {
            if (!wizard.spellbook.StateOf<Aiming>(this).isAiming)
                return;

            stats.IsRooted = true;
            stats.IsHeldStill = !wizard.movement.IsGrounded;
        }

        public override void OnHeld(PlayerLogic wizard, float heldSeconds, float fixedDeltaTime)
        {
            if (!IsFreeToFling(wizard))
            {
                StopAiming(wizard);
                return;
            }

            Aiming aiming = wizard.spellbook.StateOf<Aiming>(this);

            if (!aiming.isAiming)
                StartAiming(wizard, aiming);

            TurnTheAim(wizard, aiming, fixedDeltaTime);
            ShowArrow(wizard, aiming);
        }

        public override void OnChargeLost(PlayerLogic wizard) => StopAiming(wizard);

        public override void OnReleased(PlayerLogic wizard, float heldSeconds)
        {
            Aiming aiming = wizard.spellbook.StateOf<Aiming>(this);

            if (!aiming.isAiming)
                return;

            StopAiming(wizard);

            if (!IsFreeToFling(wizard) || !wizard.spellbook.TryFire(this))
                return;

            wizard.TryFling(CalculateLaunch(wizard, aiming));
        }

        public override void OnEquipped(PlayerLogic wizard) =>
            HideArrow(wizard, wizard.spellbook.StateOf<Aiming>(this));

        protected override void Validate()
        {
            highestAngle = Mathf.Max(lowestAngle, highestAngle);
            startAngle = Mathf.Clamp(startAngle, lowestAngle, highestAngle);

            ValidateTiers(tiers);
        }

        protected override void CleanUp(PlayerLogic wizard) => StopAiming(wizard);

        bool IsFreeToFling(PlayerLogic wizard)
        {
            if (!wizard.CanBeFlung)
                return false;

            if (IsStanding(wizard))
                return true;

            return PickTier(tiers, wizard).canFlingWhileTumbling && wizard.spellbook.HasUsesLeft(this);
        }

        static bool IsStanding(PlayerLogic wizard) =>
            wizard.State == PlayerState.Normal && wizard.movement.IsGrounded;

        static float FaceTheWay(float angle, int facing) => facing < 0 ? HalfTurn - angle : angle;

        void StartAiming(PlayerLogic wizard, Aiming aiming)
        {
            aiming.isAiming = true;
            aiming.angle = startAngle;
            aiming.worldAngle = FaceTheWay(startAngle, wizard.movement.Facing);
        }

        void TurnTheAim(PlayerLogic wizard, Aiming aiming, float fixedDeltaTime)
        {
            if (IsStanding(wizard))
                TurnUpOrDown(wizard, aiming, fixedDeltaTime);
            else
                TurnAllTheWayRound(wizard, aiming, fixedDeltaTime);
        }

        void TurnUpOrDown(PlayerLogic wizard, Aiming aiming, float fixedDeltaTime)
        {
            float upOrDown = wizard.Steering.Move.y;

            if (Mathf.Abs(upOrDown) >= StickDeadzone)
            {
                float turned = aiming.angle + upOrDown * aimSpeed * fixedDeltaTime;
                aiming.angle = Mathf.Clamp(turned, lowestAngle, highestAngle);
            }

            aiming.worldAngle = FaceTheWay(aiming.angle, wizard.movement.Facing);
        }

        void TurnAllTheWayRound(PlayerLogic wizard, Aiming aiming, float fixedDeltaTime)
        {
            Vector2 held = wizard.Steering.Move;

            if (held.magnitude < StickDeadzone)
                return;

            float wanted = Mathf.Atan2(held.y, held.x) * Mathf.Rad2Deg;
            aiming.worldAngle = Mathf.MoveTowardsAngle(aiming.worldAngle, wanted,
                                                       airAimSpeed * fixedDeltaTime);
        }

        Vector2 CalculateLaunch(PlayerLogic wizard, Aiming aiming)
        {
            float radians = aiming.worldAngle * Mathf.Deg2Rad;

            var direction = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians));
            return direction * PickTier(tiers, wizard).speed;
        }

        void ShowArrow(PlayerLogic wizard, Aiming aiming)
        {
            FlingArrow arrow = FindArrow(wizard, aiming);

            if (arrow != null)
                arrow.Show(wizard.movement.Position, CalculateLaunch(wizard, aiming));
        }

        void HideArrow(PlayerLogic wizard, Aiming aiming)
        {
            FlingArrow arrow = FindArrow(wizard, aiming);

            if (arrow != null)
                arrow.Hide();
        }

        FlingArrow FindArrow(PlayerLogic wizard, Aiming aiming)
        {
            if (aiming.hasSearched || wizard.Rig == null)
                return aiming.arrow;

            aiming.hasSearched = true;
            aiming.arrow = wizard.Rig.GetComponentInChildren<FlingArrow>(true);

            if (aiming.arrow == null)
                Debug.LogWarning($"'{name}' found no Fling Arrow under the wizard, so aiming " +
                                 "shows no arrow. Add the Fling Arrow component to your arrow " +
                                 "object and place it under the wizard.", this);

            return aiming.arrow;
        }

        void StopAiming(PlayerLogic wizard)
        {
            Aiming aiming = wizard.spellbook.StateOf<Aiming>(this);

            aiming.isAiming = false;
            HideArrow(wizard, aiming);
        }

        [System.Serializable]
        public class Tier : ITier
        {
            [Tooltip("How fast the throw sends the wizard at this rank, in boxes per second. A " +
                     "run is about 4, for scale.")]
            [Min(0f)] public float speed = 9f;

            [Tooltip("Off: the wizard can only fling standing on the ground. On: they can also " +
                     "fling in mid-air or mid-tumble, aiming all the way round, and while they aim " +
                     "there they hang still in a ragdoll pose. Uses Per Level limits how many of " +
                     "those mid-air flings a level allows, shown as pips on the HUD; flings from " +
                     "the ground are never counted. The throw changes where they go but never " +
                     "saves them: the fall is still counted from the highest point before it, so " +
                     "a long drop still hurts.")]
            public bool canFlingWhileTumbling = false;

            public void Validate() => speed = Mathf.Max(0f, speed);
        }

        class Aiming
        {
            public FlingArrow arrow;
            public bool hasSearched;
            public bool isAiming;
            public float angle;
            public float worldAngle;
        }
    }
}
