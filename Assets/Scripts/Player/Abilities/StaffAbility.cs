using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Staff", fileName = "Staff")]
    public class StaffAbility : Ability
    {
        [Header("Climbing and Planting")]
        [Tooltip("How every staff climbs, raises and plants, the same at every rank; only Safe Drop Bonus is set per staff.")]
        [SerializeField] StaffHandling handling = new StaffHandling();

        [Header("Staff Flight")]
        [Tooltip("How the staff floats while the button is held and plants itself, the same at every rank.")]
        [SerializeField] StaffFloating floating = new StaffFloating();

        public override void ModifyStats(PlayerLogic wizard, PlayerLogic.Modifiers stats)
        {
            wizard.UseStaffHandling(handling);
            wizard.SelectStaff(wizard.spellbook.RankOf(this));

            if (wizard.IsStaffFloating)
                stats.IsRooted = true;
        }

        public override bool CanCast(PlayerLogic wizard) =>
            wizard.IsOnStaff || wizard.IsStaffFloating || wizard.IsStaffWaiting ||
            (wizard.IsStaffFree &&
             (wizard.movement.IsGrounded || wizard.CanCatchLedge(floating, out _)));

        public override void OnHeld(PlayerLogic wizard, float heldSeconds, float fixedDeltaTime)
        {
            Aim aim = wizard.spellbook.StateOf<Aim>(this);

            if (!aim.isPressed)
                StartPress(wizard, aim);

            if (wizard.IsOnStaff || wizard.IsStaffWaiting)
                aim.hasPlantedTheStaff = true;

            if (aim.hasLetGoOfTheStaff)
                return;

            if (wizard.IsStaffFloating)
                wizard.FloatStaff(fixedDeltaTime);
            else if (wizard.IsStaffFree)
                SendTheStaffOut(wizard, aim);
        }

        public override void OnReleased(PlayerLogic wizard, float heldSeconds) => EndPress(wizard);

        public override void OnChargeLost(PlayerLogic wizard) => EndPress(wizard);

        public override string WhyNot(PlayerLogic wizard)
        {
            if (!wizard.HasPole)
                return "there is no Staff object under the wizard to plant";

            if (!wizard.Pole.HasHook)
                return "the staff has no Climb Check collider";

            if (wizard.Pole.IsPlanted && wizard.Pole.Mode != StaffMode.Ladder)
                return "the staff is already out, laid flat";

            if (wizard.State != PlayerState.Normal)
                return $"you are {wizard.State}";

            if (!wizard.Pole.IsReady)
                return "the staff is still being brought back to hand, " +
                       $"{wizard.Pole.CooldownLeft:0.00}s to go";

            return ExplainWhyNoClimb(wizard.movement);
        }

        protected override void Validate() => floating.Validate();

        protected override void CleanUp(PlayerLogic wizard)
        {
            wizard.spellbook.StateOf<Aim>(this).Clear();
            wizard.CallStaffBack();
        }

        static void StartPress(PlayerLogic wizard, Aim aim)
        {
            aim.isPressed = true;
            aim.hasLetGoOfTheStaff = wizard.IsOnStaff;

            if (wizard.IsOnStaff)
                wizard.DropFromStaff();
            else if (wizard.IsStaffWaiting)
                wizard.CallStaffBack();
        }

        void EndPress(PlayerLogic wizard)
        {
            wizard.spellbook.StateOf<Aim>(this).Clear();

            if (wizard.IsStaffFloating)
                wizard.CallStaffBack();

            wizard.LowerStaff();
        }

        void SendTheStaffOut(PlayerLogic wizard, Aim aim)
        {
            if (aim.hasPlantedTheStaff && wizard.movement.IsGrounded)
            {
                wizard.LowerStaff();
                return;
            }

            wizard.GrabBooksWithStaff();

            if (wizard.movement.IsGrounded)
                wizard.TryLiftStaffOff(floating);
            else
                ReachForALedge(wizard);
        }

        void ReachForALedge(PlayerLogic wizard)
        {
            wizard.RaiseStaff();
            wizard.TryCatchLedge(floating);
        }

        static string ExplainWhyNoClimb(PlayerLogic.Movement movement)
        {
            string rise = $"the ledge is {movement.ClimbRise:0.00} boxes up";

            return movement.WhyNoClimb switch
            {
                PlayerLogic.Movement.ClimbRefusal.NotLooking =>
                    "you are not standing on anything and Catch Ledges In The Air is off",
                PlayerLogic.Movement.ClimbRefusal.NoLedge => "no ledge within the staff's reach",
                PlayerLogic.Movement.ClimbRefusal.TooFar => "the ledge is too far to get on",
                PlayerLogic.Movement.ClimbRefusal.TooHigh => $"{rise}, too high to climb",
                PlayerLogic.Movement.ClimbRefusal.NoRoomOnTop => $"{rise}, with no room on top",
                PlayerLogic.Movement.ClimbRefusal.NoHeadroom => $"{rise}, with no headroom",
                _ => null
            };
        }

        class Aim
        {
            public bool isPressed;
            public bool hasLetGoOfTheStaff;
            public bool hasPlantedTheStaff;

            public void Clear()
            {
                isPressed = false;
                hasLetGoOfTheStaff = false;
                hasPlantedTheStaff = false;
            }
        }
    }
}
