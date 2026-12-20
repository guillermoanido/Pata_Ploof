using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Staff", fileName = "Staff")]
    public class StaffAbility : Ability
    {
        [Header("Floating")]
        [Tooltip("How the staff flies while the button is held, and how it plants itself. The same " +
                 "at every rank: a longer staff only climbs higher and hangs lower.")]
        public StaffFloating floating = new StaffFloating();

        public override void ModifyStats(PlayerLogic wizard, PlayerLogic.Modifiers stats)
        {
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
                return "the staff has no Climb Check collider, so it has nothing to look with";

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

            wizard.RaiseStaff();
            wizard.GrabBooksWithStaff();

            if (!wizard.TryCatchLedge(floating))
                wizard.TryLiftStaffOff(floating);
        }

        static string ExplainWhyNoClimb(PlayerLogic.Movement movement)
        {
            switch (movement.WhyNoClimb)
            {
                case PlayerLogic.Movement.ClimbRefusal.NotLooking:
                    return "Catch Ledges In The Air is off, and you are not standing on anything " +
                           "to float the staff from";

                case PlayerLogic.Movement.ClimbRefusal.NoLedge:
                    return "there is no ledge within the staff's reach - get closer to one";

                case PlayerLogic.Movement.ClimbRefusal.TooFar:
                    return "there is a ledge within the staff's reach, but it is too far from the " +
                           "wizard to get on - see Mount Reach on the Staff asset";

                case PlayerLogic.Movement.ClimbRefusal.TooHigh:
                    return $"the ledge is {movement.ClimbRise:0.00} boxes above the feet, higher " +
                           "than this staff can climb";

                case PlayerLogic.Movement.ClimbRefusal.NoRoomOnTop:
                    return $"the ledge is {movement.ClimbRise:0.00} boxes above the feet, which " +
                           "the staff can reach, but the wizard does not fit standing on it - " +
                           "something is in the way just past the lip";

                case PlayerLogic.Movement.ClimbRefusal.NoHeadroom:
                    return $"the ledge is {movement.ClimbRise:0.00} boxes above the feet, which " +
                           "the staff can reach, but something is in the way directly above the " +
                           "wizard's head";
            }

            return null;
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
