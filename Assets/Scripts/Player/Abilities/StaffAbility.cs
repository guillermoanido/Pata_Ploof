using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Staff", fileName = "Staff")]
    public class StaffAbility : Ability
    {
        [Header("Controls")]
        [Tooltip("A press shorter than this locks the staff looking down, or unlocks it. While " +
                 "it is locked, the wizard climbs down it at the next ledge they reach - or, " +
                 "stood on a Wooden Platform, straight down through the planks where they stand, " +
                 "exactly like a ledge. Hold it longer and the staff lifts off and floats " +
                 "instead. A tap while the staff stands planted on its own calls it back.")]
        [Min(0.01f)] public float tapSeconds = 0.2f;

        [Tooltip("Shown in the HUD slot while the staff is looking down. Empty keeps the normal icon.")]
        public Sprite lookingDownIcon;

        [Header("Floating")]
        [Tooltip("How the staff flies while the button is held, and how it plants itself. The same " +
                 "at every rank: a longer staff only climbs higher and hangs lower.")]
        public StaffFloating floating = new StaffFloating();

        public override Sprite IconFor(PlayerLogic wizard) =>
            wizard.IsStaffLookingDown && lookingDownIcon != null ? lookingDownIcon : icon;

        public override void ModifyStats(PlayerLogic wizard, PlayerLogic.Modifiers stats)
        {
            wizard.SelectStaff(wizard.spellbook.RankOf(this));

            if (wizard.IsStaffFloating)
                stats.IsRooted = true;
        }

        public override bool CanCast(PlayerLogic wizard) =>
            wizard.IsOnStaff || wizard.IsStaffLookingDown || wizard.IsStaffFloating ||
            wizard.IsStaffWaiting ||
            (wizard.IsStaffFree && (wizard.movement.IsGrounded || wizard.CanClimbHere));

        public override void OnHeld(PlayerLogic wizard, float heldSeconds, float fixedDeltaTime)
        {
            Aim aim = wizard.spellbook.StateOf<Aim>(this);

            if (!aim.isPressed)
                StartPress(wizard, aim);

            if (wizard.IsOnStaff || wizard.IsStaffWaiting)
                aim.hasPlantedTheStaff = true;

            if (aim.hasLetGoOfTheStaff || heldSeconds < tapSeconds)
                return;

            if (wizard.IsStaffFloating)
                wizard.FloatStaff(fixedDeltaTime);
            else if (wizard.IsStaffFree)
                RaiseThenLiftOff(wizard, aim);
        }

        public override void OnReleased(PlayerLogic wizard, float heldSeconds)
        {
            Aim aim = wizard.spellbook.StateOf<Aim>(this);

            bool tapped = heldSeconds <= tapSeconds && !aim.hasLetGoOfTheStaff &&
                          !aim.hasCalledTheStaffBack;

            aim.Clear();
            BringBackIfFloating(wizard);

            if (tapped)
            {
                wizard.AimStaffDown(!wizard.IsStaffLookingDown);
                return;
            }

            LowerStaffUnlessLookingDown(wizard);
        }

        public override void OnChargeLost(PlayerLogic wizard)
        {
            Aim aim = wizard.spellbook.StateOf<Aim>(this);

            aim.Clear();
            BringBackIfFloating(wizard);
            LowerStaffUnlessLookingDown(wizard);
        }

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

            if (wizard.movement.TryFindLedgeEdge(out _))
                return "the drop here is too shallow for the staff to reach down into";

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
            aim.hasCalledTheStaffBack = wizard.IsStaffWaiting;

            if (aim.hasLetGoOfTheStaff)
                wizard.DropFromStaff();

            if (aim.hasCalledTheStaffBack)
                wizard.CallStaffBack();
        }

        void RaiseThenLiftOff(PlayerLogic wizard, Aim aim)
        {
            if (wizard.IsStaffLookingDown)
                wizard.AimStaffDown(false);

            wizard.RaiseStaff();
            wizard.GrabBooksWithStaff();

            if (!wizard.TryClimbStaff() && !aim.hasPlantedTheStaff)
                wizard.TryLiftStaffOff(floating);
        }

        static void BringBackIfFloating(PlayerLogic wizard)
        {
            if (wizard.IsStaffFloating)
                wizard.CallStaffBack();
        }

        static void LowerStaffUnlessLookingDown(PlayerLogic wizard)
        {
            if (!wizard.IsStaffLookingDown)
                wizard.LowerStaff();
        }

        static string ExplainWhyNoClimb(PlayerLogic.Movement movement)
        {
            switch (movement.WhyNoClimb)
            {
                case PlayerLogic.Movement.ClimbRefusal.NotStanding:
                    return movement.catchLedgesInTheAir
                        ? "there is nothing here to raise the staff against"
                        : "you are not stood on anything to raise the staff from";

                case PlayerLogic.Movement.ClimbRefusal.NoWall:
                    return "the staff's hook is not touching anything - walk closer, or move " +
                           "the Climb Check collider so it reaches further out";

                case PlayerLogic.Movement.ClimbRefusal.NothingOnTop:
                    return "the hook is touching something, but there is no surface inside the " +
                           "hook itself to catch on - it is against a face, not a lip";

                case PlayerLogic.Movement.ClimbRefusal.LowEnoughToStepUp:
                    return $"the top is only {movement.ClimbRise:0.00} boxes up, low enough to " +
                           "walk up without the staff";

                case PlayerLogic.Movement.ClimbRefusal.TooTall:
                    return $"what the hook caught carries on above it, so there is no top to " +
                           $"climb onto - the hook reaches {movement.ClimbReach:0.00} boxes up";

                case PlayerLogic.Movement.ClimbRefusal.NoRoomOnTop:
                    return $"the top is {movement.ClimbRise:0.00} boxes up, which the staff can " +
                           "reach, but the wizard does not fit standing on it - something is in " +
                           "the way just past the lip";

                case PlayerLogic.Movement.ClimbRefusal.NoHeadroom:
                    return $"the top is {movement.ClimbRise:0.00} boxes up, which the staff can " +
                           "reach, but something is in the way directly above the wizard's head";
            }

            return null;
        }

        class Aim
        {
            public bool isPressed;
            public bool hasLetGoOfTheStaff;
            public bool hasCalledTheStaffBack;
            public bool hasPlantedTheStaff;

            public void Clear()
            {
                isPressed = false;
                hasLetGoOfTheStaff = false;
                hasCalledTheStaffBack = false;
                hasPlantedTheStaff = false;
            }
        }
    }
}
