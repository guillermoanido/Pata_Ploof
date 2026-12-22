using System.Collections.Generic;
using UnityEngine;

namespace FallingWizard.Player
{
    [CreateAssetMenu(menuName = "Falling Wizard/Spellbook", fileName = "Spellbook")]
    public class AbilityBook : ScriptableObject
    {
        public const string ResourcePath = "Spellbook";

        [Header("Catalogue")]
        [Tooltip("Every spell in the game, in the order they are found.")]
        [SerializeField] List<Ability> spells = new List<Ability>();

        [Header("Starting Kit")]
        [Tooltip("Spells owned for free from the first frame of a new game, where the Staff belongs.")]
        [SerializeField] List<Ability> known = new List<Ability>();

        public IReadOnlyList<Ability> Spells => spells;

        public IReadOnlyList<Ability> Known => known;

        void OnValidate()
        {
            WarnAboutSharedFixedSlots();
            WarnAboutKitSpellsMissingFromCatalogue();
        }

        public Ability Find(string key)
        {
            if (string.IsNullOrEmpty(key))
                return null;

            foreach (Ability spell in spells)
                if (spell != null && spell.Key == key)
                    return spell;

            return null;
        }

        void WarnAboutSharedFixedSlots()
        {
            for (int i = 0; i < spells.Count; i++)
            {
                Ability spell = spells[i];

                if (spell == null || !spell.IsLocked || spell.FixedSlot < 0)
                    continue;

                for (int j = i + 1; j < spells.Count; j++)
                {
                    Ability other = spells[j];

                    if (other != null && other.IsLocked && other.FixedSlot == spell.FixedSlot)
                        Debug.LogWarning($"'{spell.name}' and '{other.name}' both claim slot " +
                                         $"{spell.FixedSlot}, so one will push the other out.", this);
                }
            }
        }

        void WarnAboutKitSpellsMissingFromCatalogue()
        {
            foreach (Ability spell in known)
            {
                if (spell != null && !spells.Contains(spell))
                    Debug.LogWarning($"'{spell.name}' is in the starting kit but not the " +
                                     "catalogue.", this);
            }
        }
    }
}
