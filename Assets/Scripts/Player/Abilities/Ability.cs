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

        [Header("Spell")]
        [Tooltip("Name shown to the player, unless the 'ability.<id>.name' line in Game Text sets one.")]
        [SerializeField] string displayName = "Spell";

        [TextArea]
        [Tooltip("What the spell does, unless the 'ability.<id>.desc' line in Game Text sets it.")]
        [SerializeField] string description = "";

        [Tooltip("Icon on the HUD and on Spell Pickups, imported at 32 pixels per unit with point filter.")]
        [SerializeField] Sprite icon;

        [Header("Casting")]
        [Tooltip("Seconds before the spell can be cast again, counted from when it ends.")]
        [Min(0f)] [SerializeField] float cooldown = 0f;

        [Tooltip("Seconds the spell stays lit after casting; 0 acts at once and does not linger.")]
        [Min(0f)] [SerializeField] float activeDuration = 0f;

        [Tooltip("Casts allowed per level, refilled on entering a level; 0 is unlimited.")]
        [FormerlySerializedAs("usesPerRun")]
        [Min(0)] [SerializeField] int usesPerLevel = 0;

        [Tooltip("Extra casts per level that each upgrade adds; ignored while Uses Per Level is 0.")]
        [Min(0)] [SerializeField] int usesAddedPerRank = 0;

        [Header("Button")]
        [Tooltip("A press this many seconds early still counts, so the button can be hit just before reaching a ledge.")]
        [Min(0f)] [SerializeField] float pressBuffer = 0.12f;

        [Tooltip("Charges while the button is held and fires on release; set Press Buffer to 0 with it.")]
        [SerializeField] bool chargesOnHold = false;

        [Tooltip("A passive spell has no button but still takes up one of the four slots.")]
        [SerializeField] bool passive = false;

        [Header("Save and Slot")]
        [Tooltip("Key the save remembers this spell by, the file name when empty; changing it forgets the spell in saves.")]
        [SerializeField] string id = "";

        [Tooltip("Keeps the spell in its slot on the skill screen, which only the Staff wants.")]
        [SerializeField] bool locked = false;

        [Tooltip("The slot a locked spell always sits in, counted from 0; -1 lets the player place it.")]
        [Range(NoFixedSlot, LastSlot)] [SerializeField] int fixedSlot = NoFixedSlot;

        [Header("Upgrades")]
        [Tooltip("One entry per upgrade after learning the spell: its Knowledge cost and skill card text.")]
        [SerializeField] Upgrade[] upgrades = new Upgrade[0];

        public Sprite Icon => icon;

        public float Cooldown => cooldown;

        public float ActiveDuration => activeDuration;

        public float PressBuffer => pressBuffer;

        public bool IsChargedOnHold => chargesOnHold;

        public bool IsPassive => passive;

        public bool IsLocked => locked;

        public int FixedSlot => fixedSlot;

        public int MaxRank => upgrades != null ? upgrades.Length + 1 : 1;

        public bool HasUpgrades => upgrades != null && upgrades.Length > 0;

        public string Key => string.IsNullOrEmpty(id) ? name : id;

        public string LocKey => Loc.AbilityPrefix + Key;

        public string Name => Loc.Text(LocKey + ".name", displayName);

        public string Description => Loc.Text(LocKey + ".desc", description);

        void OnValidate() => Validate();

        public virtual int UsesPerLevelAt(int rank) =>
            usesPerLevel <= 0 ? 0 : usesPerLevel + usesAddedPerRank * Mathf.Max(0, rank - 1);

        public Upgrade NextUpgrade(int rank) =>
            upgrades != null && rank >= 1 && rank <= upgrades.Length ? upgrades[rank - 1] : null;

        public string UpgradeTitle(int rank)
        {
            Upgrade step = NextUpgrade(rank);

            return step == null
                ? string.Empty
                : Loc.Text($"{LocKey}.upgrade.{rank - 1}.title", step.Title);
        }

        public string UpgradeDescription(int rank)
        {
            Upgrade step = NextUpgrade(rank);

            return step == null
                ? string.Empty
                : Loc.Text($"{LocKey}.upgrade.{rank - 1}.desc", step.Description);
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

        protected void ValidateTiers<T>(T[] tiers)
        {
            int count = tiers != null ? tiers.Length : 0;

            if (count > 0 && count < MaxRank)
                Debug.LogWarning($"'{name}' has {count} rank block(s) for {MaxRank} ranks; " +
                                 "higher ranks repeat the last one.", this);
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

        [Serializable]
        public class Upgrade
        {
            [Tooltip("Knowledge it costs to raise the spell to this rank.")]
            [Min(0)] [SerializeField] int cost = 1;

            [Tooltip("Short name for the rank on the upgrade button, unless its Game Text line sets one.")]
            [SerializeField] string title = "";

            [TextArea]
            [Tooltip("One sentence on what the rank buys, shown on the skill card unless its Game Text line sets one.")]
            [SerializeField] string description = "";

            public int Cost => cost;

            public string Title => title;

            public string Description => description;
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
