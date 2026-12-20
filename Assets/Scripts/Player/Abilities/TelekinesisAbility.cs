using System.Collections.Generic;
using FallingWizard.World;
using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Abilities/Telekinesis", fileName = "Telekinesis")]
    public class TelekinesisAbility : Ability
    {
        const string AuraName = "Telekinesis Aura";
        const string ReachName = "Telekinesis Reach";

        const float ShortestReach = 1f;
        const float ShortestSleep = 0.5f;

        static readonly List<Collider2D> InReach = new List<Collider2D>();

        [Header("Reach")]
        [Tooltip("How far the push of magic reaches, in boxes, all round the wizard. A mage is " +
                 "one box. It is the same at every rank: upgrades make things stay stopped " +
                 "longer, never reach further. Doors, hazards and moving platforms answer through " +
                 "walls; books only come when nothing solid is in the way. While the spell is " +
                 "ready and has something to act on, the wizard's 'Telekinesis Aura' and " +
                 "'Telekinesis Reach' children are switched on, and the particle circle of the " +
                 "second is sized to this number, so it draws the edge of the reach.")]
        [Min(ShortestReach)] public float reach = 4f;

        [Header("Ranks")]
        [Tooltip("One block per rank. Element 0 is what learning it gives you.")]
        public Tier[] tiers = { new Tier() };

        public override void OnEquipped(PlayerLogic wizard) => ShowAura(wizard, false);

        public override void ModifyStats(PlayerLogic wizard, PlayerLogic.Modifiers stats)
        {
            bool isAvailable = wizard.spellbook.IsReadyToCast(this) && CanCast(wizard);

            if (isAvailable != wizard.spellbook.StateOf<Aura>(this).isShown)
                ShowAura(wizard, isAvailable);
        }

        public override bool CanCast(PlayerLogic wizard) =>
            wizard.State == PlayerState.Normal && CountThingsToMove(wizard) > 0;

        public override string WhyNot(PlayerLogic wizard)
        {
            if (wizard.State != PlayerState.Normal)
                return $"you are {wizard.State} and cannot reach for anything";

            if (CountThingsToMove(wizard) == 0)
                return $"nothing within {reach} boxes of you to open, stop or fetch: no shut " +
                       "Magic Door, no moving platform, trap or hazard with Can Sleep ticked that " +
                       "is awake, and no Knowledge without a wall or a shut door in the way";

            return null;
        }

        public override bool OnCast(PlayerLogic wizard)
        {
            float seconds = PickTier(tiers, wizard).sleepSeconds;
            List<Collider2D> things = FindEverythingInReach(wizard);
            int moved = PullBooks(wizard, things);

            foreach (Collider2D thing in things)
            {
                if (TryOpenDoor(thing) || TryPutToSleep(thing, seconds))
                    moved++;
            }

            return moved > 0;
        }

        protected override void Validate()
        {
            reach = Mathf.Max(ShortestReach, reach);
            ValidateTiers(tiers);
        }

        protected override void CleanUp(PlayerLogic wizard) => ShowAura(wizard, false);

        void ShowAura(PlayerLogic wizard, bool isShown)
        {
            Aura aura = wizard.spellbook.StateOf<Aura>(this);

            aura.isShown = isShown;
            aura.glow.Show(wizard, this, isShown);
            aura.area.Show(wizard, this, isShown);

            if (isShown)
                FitToReach(aura.area.Find(wizard, this));
        }

        void FitToReach(GameObject area)
        {
            if (area == null || !area.TryGetComponent(out ParticleSystem particles))
                return;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.radius = reach;
        }

        int CountThingsToMove(PlayerLogic wizard)
        {
            int count = 0;

            foreach (Collider2D thing in FindEverythingInReach(wizard))
                if (IsShutDoor(thing) || IsAwake(thing) ||
                    PulledPickup.CanPull(thing, EyeOf(wizard)))
                    count++;

            return count;
        }

        static int PullBooks(PlayerLogic wizard, List<Collider2D> things)
        {
            int pulled = 0;

            foreach (Collider2D thing in things)
                if (PulledPickup.TryPull(thing, EyeOf(wizard), PlayerCharacter.Instance))
                    pulled++;

            return pulled;
        }

        static Vector2 EyeOf(PlayerLogic wizard) => wizard.movement.HitboxBounds.center;

        List<Collider2D> FindEverythingInReach(PlayerLogic wizard)
        {
            Physics2D.OverlapCircle(wizard.movement.Position, reach, ContactFilter2D.noFilter,
                InReach);

            return InReach;
        }

        static bool IsShutDoor(Collider2D thing)
        {
            var door = thing.GetComponent<MagicDoor>();
            return door != null && !door.IsOpen;
        }

        static bool IsAwake(Collider2D thing)
        {
            var sleeper = thing.GetComponentInParent<ISleepable>();
            return sleeper != null && sleeper.CanSleepNow;
        }

        static bool TryOpenDoor(Collider2D thing)
        {
            var door = thing.GetComponent<MagicDoor>();
            return door != null && door.TryOpen();
        }

        static bool TryPutToSleep(Collider2D thing, float seconds)
        {
            var sleeper = thing.GetComponentInParent<ISleepable>();
            return sleeper != null && sleeper.CanSleepNow && sleeper.TrySleep(seconds);
        }

        [System.Serializable]
        public class Tier : ITier
        {
            [Tooltip("Seconds a platform, trap or hazard caught in it stays stopped at this rank. " +
                     "Doors stay open for good.")]
            [Min(ShortestSleep)] public float sleepSeconds = 3f;

            public void Validate() => sleepSeconds = Mathf.Max(ShortestSleep, sleepSeconds);
        }

        class Aura
        {
            public readonly WizardEffect glow = new WizardEffect(AuraName);
            public readonly WizardEffect area = new WizardEffect(ReachName);
            public bool isShown;
        }
    }
}
