using System;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;
using UnityEngine.Events;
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

        [Header("Gift")]
        [Tooltip("What the wizard gets; use the Potion prefab for potions and the Spell Pickup " +
                 "prefab for spells.")]
        [SerializeField] Gift gives = Gift.Knowledge;

        [Tooltip("Spells only: the spell this teaches; put its icon on the Art child yourself.")]
        [SerializeField] Ability spell;

        [Tooltip("How much Knowledge, or how many hearts; a Potion is always one.")]
        [FormerlySerializedAs("hearts")]
        [Min(1)] [SerializeField] int amount = 1;

        [Tooltip("Knowledge given instead when hearts are full or the spell is already known.")]
        [FormerlySerializedAs("scrapIfFull")]
        [Min(0)] [SerializeField] int knowledgeIfFull = 3;

        [Header("Look")]
        [Tooltip("Height of the art's idle bob, in boxes; 0 holds it still.")]
        [Min(0f)] [SerializeField] float bobHeight = 0.15f;

        [Tooltip("Bobs per second.")]
        [Min(0f)] [SerializeField] float bobSpeed = 1.5f;

        [Tooltip("Optional prefab spawned where it stood when taken.")]
        [SerializeField] GameObject collectedEffect;

        [Header("Events")]
        [Tooltip("Runs when the wizard takes this; point it at something outside the pickup, which is removed straight after.")]
        [SerializeField] UnityEvent onTaken = new UnityEvent();

        [Header("Save")]
        [Tooltip("Save name; empty uses its position, so moving it makes a new pickup.")]
        [SerializeField] string id = "";

        [NonSerialized] string key;
        [NonSerialized] bool isCollected;
        [NonSerialized] Transform visual;
        [NonSerialized] Vector3 restingPoint;

        public Gift Gives => gives;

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
            onTaken.Invoke();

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

            if (!spell.IsLocked && Progress.FirstEmptySlot() != Progress.NoSlot)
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
