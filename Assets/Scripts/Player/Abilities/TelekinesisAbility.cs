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
                 "longer, never reach further. While the spell is ready and something inside " +
                 "this reach can be opened, stopped or grabbed, the wizard's 'Telekinesis Aura' " +
                 "child is switched on, and so is their 'Telekinesis Reach' child, whose " +
                 "particle circle is sized to this number so it draws the edge of the reach.")]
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
                return $"nothing within {reach} boxes of you to open, stop or grab: no shut " +
                       "Magic Door, no pickup, and no moving platform, trap or hazard with Can " +
                       "Sleep ticked that is awake";

            return null;
        }

        public override bool OnCast(PlayerLogic wizard)
        {
            float seconds = PickTier(tiers, wizard).sleepSeconds;
            int moved = 0;

            foreach (Collider2D thing in FindEverythingInReach(wizard))
            {
                if (TryOpenDoor(thing) || TryPutToSleep(thing, seconds) || TryGrab(thing, wizard))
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
                if (IsShutDoor(thing) || IsAwake(thing) || IsLoosePickup(thing))
                    count++;

            return count;
        }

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

        static bool IsLoosePickup(Collider2D thing)
        {
            var pickup = thing.GetComponent<Pickup>();
            return pickup != null && pickup.CanBeTaken;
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

        static bool TryGrab(Collider2D thing, PlayerLogic wizard)
        {
            var pickup = thing.GetComponent<Pickup>();

            if (pickup == null || !pickup.CanBeTaken)
                return false;

            pickup.TakeFor(wizard);
            return true;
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
