using System;
using FallingWizard.Core;
using FallingWizard.Localization;
using UnityEngine;
using UnityEngine.Serialization;

namespace FallingWizard.Player
{
    public abstract class Ability : ScriptableObject
    {
        public const float NotCharging = -1f;

        const int NoFixedSlot = -1;

        const int LastSlot = Progress.SlotCount - 1;

        [Header("Identity")]
        [Tooltip("Key this spell is remembered by. Leave empty to use the asset's file name. " +
                 "Once a save exists, changing it forgets the spell.")]
        public string id = "";

        [Tooltip("Name shown to the player. The 'ability.<id>.name' line in Game Text overrides " +
                 "it.")]
        public string displayName = "Spell";

        [TextArea]
        [Tooltip("Note on what it does. The skill card shows the 'ability.<id>.desc' line in " +
                 "Game Text.")]
        public string description = "";

        [Tooltip("HUD icon. Same import settings as the rest of the art: 32 pixels per unit, " +
                 "point filter.")]
        public Sprite icon;

        [Header("Slot")]
        [Tooltip("Cannot be moved out of its slot at the skill screen. Only the Staff wants this.")]
        public bool locked = false;

        [Tooltip("The slot a locked spell always sits in, from 0. -1 lets the player place it.")]
        [Range(NoFixedSlot, LastSlot)] public int fixedSlot = NoFixedSlot;

        [Header("Input")]
        [Tooltip("A passive has no button. It still takes up one of the four slots, so bringing " +
                 "one is a real choice.")]
        public bool passive = false;

        [Tooltip("A press this many seconds early still counts, so you can hit the button just " +
                 "before reaching a ledge.")]
        [Min(0f)] public float pressBuffer = 0.12f;

        [Tooltip("Charges while the button is held and fires on release. Set Press Buffer to 0 " +
                 "with it.")]
        public bool chargesOnHold = false;

        [Header("Timing")]
        [Tooltip("Seconds the spell stays lit after casting. 0 means it acts instantly and does " +
                 "not linger.")]
        [Min(0f)] public float activeDuration = 0f;

        [Tooltip("Seconds before it can be cast again, counted from when it ends.")]
        [Min(0f)] public float cooldown = 0f;

        [Tooltip("Casts allowed per level, refilled on entering the level. 0 is unlimited.")]
        [FormerlySerializedAs("usesPerRun")]
        [Min(0)] public int usesPerLevel = 0;

        [Tooltip("Extra casts per level added by each upgrade. Ignored when Uses Per Level is 0.")]
        [Min(0)] public int usesAddedPerRank = 0;

        [Header("Upgrades")]
        [Tooltip("One entry per rank past the first: its cost and shop text. Empty for no " +
                 "upgrades.")]
        public Upgrade[] upgrades = new Upgrade[0];

        public bool IsPassive => passive;

        public int MaxRank => upgrades != null ? upgrades.Length + 1 : 1;

        public bool HasUpgrades => upgrades != null && upgrades.Length > 0;

        public string Key => string.IsNullOrEmpty(id) ? name : id;

        public string LocKey => Loc.AbilityPrefix + Key;

        public string Name => Loc.Text(LocKey + ".name", displayName);

        void OnValidate()
        {
            if (upgrades != null)
                foreach (Upgrade step in upgrades)
                    step?.Validate();

            Validate();
        }

        public virtual int UsesPerLevelAt(int rank) =>
            usesPerLevel <= 0 ? 0 : usesPerLevel + usesAddedPerRank * Mathf.Max(0, rank - 1);

        public Upgrade NextUpgrade(int rank) =>
            upgrades != null && rank >= 1 && rank <= upgrades.Length ? upgrades[rank - 1] : null;

        public string UpgradeTitle(int rank)
        {
            Upgrade step = NextUpgrade(rank);

            return step == null
                ? string.Empty
                : Loc.Text($"{LocKey}.upgrade.{rank - 1}.title", step.title);
        }

        public string UpgradeDescription(int rank)
        {
            Upgrade step = NextUpgrade(rank);

            return step == null
                ? string.Empty
                : Loc.Text($"{LocKey}.upgrade.{rank - 1}.desc", step.description);
        }

        public virtual void OnEquipped(PlayerLogic wizard) { }

        public virtual void OnUnequipped(PlayerLogic wizard) => CleanUp(wizard);

        public virtual void OnRunReset(PlayerLogic wizard) => CleanUp(wizard);

        public virtual void ModifyStats(PlayerLogic wizard, PlayerLogic.Modifiers stats) { }

        public virtual void ModifyStatsWhileLit(PlayerLogic wizard, PlayerLogic.Modifiers stats) { }

        public virtual Sprite IconFor(PlayerLogic wizard) => icon;

        public virtual Color IconTintFor(PlayerLogic wizard) => Color.white;

        public virtual float ChargeFor(PlayerLogic wizard) => NotCharging;

        public virtual void OnHeld(PlayerLogic wizard, float heldSeconds, float fixedDeltaTime) { }

        public virtual void OnReleased(PlayerLogic wizard, float heldSeconds) { }

        public virtual void OnChargeLost(PlayerLogic wizard) { }

        public virtual bool CanCast(PlayerLogic wizard) => true;

        public virtual bool IsCountedCast(PlayerLogic wizard) => true;

        public virtual string WhyNot(PlayerLogic wizard) => null;

        public virtual bool OnCast(PlayerLogic wizard) => false;

        public virtual void OnLit(PlayerLogic wizard, float fixedDeltaTime) { }

        public virtual void OnEnded(PlayerLogic wizard) { }

        protected virtual void Validate() { }

        protected virtual void CleanUp(PlayerLogic wizard) { }

        protected void ValidateTiers(ITier[] tiers)
        {
            if (tiers != null)
                foreach (ITier tier in tiers)
                    tier?.Validate();

            WarnIfTooFewTiers(tiers != null ? tiers.Length : 0);
        }

        protected T PickTier<T>(T[] tiers, PlayerLogic wizard) where T : class, new() =>
            TierAt(tiers, wizard.spellbook.RankOf(this));

        protected static T TierAt<T>(T[] tiers, int rank) where T : class, new()
        {
            if (tiers == null || tiers.Length == 0)
                return new T();

            return tiers[Mathf.Clamp(rank - 1, 0, tiers.Length - 1)] ?? new T();
        }

        protected static GameObject FindChildNamed(Transform rig, string wanted)
        {
            foreach (Transform child in rig.GetComponentsInChildren<Transform>(true))
                if (child.name == wanted)
                    return child.gameObject;

            return null;
        }

        void WarnIfTooFewTiers(int count)
        {
            if (count > 0 && count < MaxRank)
                Debug.LogWarning($"'{name}' has {count} rank block(s) for {MaxRank} ranks; " +
                                 "higher ranks repeat the last one.", this);
        }

        [Serializable]
        public class Upgrade
        {
            [Tooltip("Knowledge to raise the spell to this rank.")]
            [Min(0)] public int cost = 1;

            [Tooltip("Short name for the rank on the upgrade button. The Game Text line " +
                     "overrides it.")]
            public string title = "";

            [TextArea]
            [Tooltip("One sentence on what the rank buys, shown on the skill card. The Game Text " +
                     "line overrides it.")]
            public string description = "";

            public void Validate() => cost = Mathf.Max(0, cost);
        }

        protected interface ITier
        {
            void Validate();
        }

        protected class WizardEffect
        {
            readonly string effectName;
            GameObject found;
            bool hasSearched;

            public WizardEffect(string name) => effectName = name;

            public GameObject Find(PlayerLogic wizard, Ability spell)
            {
                if (hasSearched || wizard.Rig == null)
                    return found;

                hasSearched = true;
                found = FindChildNamed(wizard.Rig, effectName);

                if (found == null)
                    Debug.LogWarning($"'{spell.name}' found no '{effectName}' under the wizard.",
                                     spell);

                return found;
            }

            public void Show(PlayerLogic wizard, Ability spell, bool isShown)
            {
                GameObject effect = Find(wizard, spell);

                if (effect != null)
                    effect.SetActive(isShown);
            }

            public void Play(PlayerLogic wizard, Ability spell)
            {
                GameObject effect = Find(wizard, spell);

                if (effect == null)
                    return;

                effect.SetActive(true);

                if (effect.TryGetComponent(out ParticleSystem particles))
                    particles.Play(true);
            }

            public void LetFade(PlayerLogic wizard, Ability spell)
            {
                GameObject effect = Find(wizard, spell);

                if (effect == null)
                    return;

                if (effect.activeInHierarchy && effect.TryGetComponent(out ParticleSystem particles))
                    particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                else
                    effect.SetActive(false);
            }
        }
    }
}
