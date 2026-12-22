using System;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace FallingWizard.World
{
    public class Pickup : Item
    {
        const float FullCircle = Mathf.PI * 2f;

        const string ScrapPrefix = "scrap";
        const string HeartPrefix = "heart";
        const string PotionPrefix = "potion";
        const string SpellPrefix = "spell";

        [Header("Identity")]
        [Tooltip("Save name. Empty uses its position, so moving it makes a new pickup.")]
        public string id = "";

        [Header("Look")]
        [Tooltip("Height of the art's idle bob, in boxes. 0 holds it still.")]
        [Min(0f)] public float bobHeight = 0.15f;

        [Tooltip("Bobs per second.")]
        [Min(0f)] public float bobSpeed = 1.5f;

        [Tooltip("Optional prefab spawned where it stood.")]
        public GameObject collectedEffect;

        [Header("Gift")]
        [Tooltip("What the wizard gets. Use the Potion prefab for potions and the Spell Pickup " +
                 "prefab for spells.")]
        public Gift gives = Gift.Knowledge;

        [Tooltip("Spells only: the spell this teaches.")]
        public Ability spell;

        [Tooltip("How much Knowledge, or how many hearts. A Potion is always one.")]
        [FormerlySerializedAs("hearts")]
        [Min(1)] public int amount = 1;

        [Tooltip("Knowledge given instead when hearts are full or the spell is known.")]
        [FormerlySerializedAs("scrapIfFull")]
        [Min(0)] public int knowledgeIfFull = 3;

        [NonSerialized] string key;
        [NonSerialized] bool isCollected;
        [NonSerialized] Transform visual;
        [NonSerialized] Vector3 restingPoint;

        public string Key
        {
            get
            {
                if (key == null)
                    key = KeyIn(SceneManager.GetActiveScene().name);

                return key;
            }
        }

        string Prefix
        {
            get
            {
                switch (gives)
                {
                    case Gift.Heart:
                        return HeartPrefix;
                    case Gift.Potion:
                        return PotionPrefix;
                    case Gift.Spell:
                        return SpellPrefix;
                    default:
                        return ScrapPrefix;
                }
            }
        }

        void OnValidate()
        {
            var art = GetComponentInChildren<SpriteRenderer>(true);

            if (gives == Gift.Spell && spell != null && spell.icon != null && art != null)
                art.sprite = spell.icon;
        }

        void Awake()
        {
            if (IsCollected(Key))
            {
                Destroy(gameObject);
                return;
            }

            FindArtToBob();
        }

        void Update()
        {
            if (visual == null || bobHeight <= 0f || bobSpeed <= 0f)
                return;

            float rise = Mathf.Sin(Time.time * bobSpeed * FullCircle) * bobHeight;
            visual.localPosition = restingPoint + new Vector3(0f, rise, 0f);
        }

        public static bool IsCollected(string key) =>
            Progress.IsTaken(key) || Keepsakes.HasPotion(key);

        public string KeyIn(string scene) =>
            string.IsNullOrEmpty(id)
                ? SaveKey.For(Prefix, scene, transform.position)
                : SaveKey.For(Prefix, scene, id);

        public bool TryCollect(PlayerCharacter wizard)
        {
            if (isCollected || wizard == null || !wizard.Logic.health.IsAlive)
                return false;

            isCollected = true;

            Give(wizard);

            if (collectedEffect != null)
                Instantiate(collectedEffect, transform.position, Quaternion.identity);

            if (gives == Gift.Knowledge)
                HangTheArtOn(wizard.Books);

            Destroy(gameObject);
            return true;
        }

        protected override void OnPlayerEntered(PlayerCharacter wizard) => TryCollect(wizard);

        void FindArtToBob()
        {
            var art = GetComponentInChildren<SpriteRenderer>();

            if (art == null || art.transform == transform)
                return;

            visual = art.transform;
            restingPoint = visual.localPosition;
        }

        void Give(PlayerCharacter wizard)
        {
            switch (gives)
            {
                case Gift.Heart:
                    GiveHeart(wizard);
                    Progress.MarkTaken(Key);
                    break;
                case Gift.Potion:
                    GivePotion(wizard);
                    break;
                case Gift.Spell:
                    GiveSpell(wizard);
                    Progress.MarkTaken(Key);
                    break;
                default:
                    Progress.AddScrap(amount);
                    Progress.MarkTaken(Key);
                    break;
            }
        }

        void GiveHeart(PlayerCharacter wizard)
        {
            if (!wizard.Logic.TryGrowHeart(amount))
                Progress.AddScrap(knowledgeIfFull);
        }

        void GivePotion(PlayerCharacter wizard)
        {
            Keepsakes.KeepPotion(Key);
            wizard.Logic.GrowPermanentHearts();
        }

        void GiveSpell(PlayerCharacter wizard)
        {
            if (spell == null)
            {
                Debug.LogWarning($"'{name}' gives a Spell but its Spell slot is empty.", this);
                return;
            }

            if (Progress.Owns(spell.Key))
            {
                Progress.AddScrap(knowledgeIfFull);
                return;
            }

            Progress.Grant(spell.Key);

            if (!spell.locked && Progress.FirstEmptySlot() != Progress.NoSlot)
                Progress.Equip(Progress.FirstEmptySlot(), spell.Key);

            wizard.Logic.spellbook.Reload();
        }

        void HangTheArtOn(BookString books)
        {
            if (books == null || visual == null)
                return;

            books.Hang(visual);
            visual = null;
        }

        public enum Gift
        {
            Knowledge,
            Heart,
            Potion,
            Spell,
        }
    }
}
