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
        [Tooltip("Leave empty and this pickup is remembered by where it stands, which survives " +
                 "renaming it and re-parenting it. Moving it makes it a new pickup. Fill it in " +
                 "when two pickups share a spot, or when you want to move one without the game " +
                 "forgetting it was taken.")]
        public string id = "";

        [Header("Look")]
        [Tooltip("Height of the idle bob, in boxes. 0 holds it still. Only the art bobs - the " +
                 "trigger and the object itself never move, because a pickup that drifts would " +
                 "keep changing the name it is remembered by.")]
        [Min(0f)] public float bobHeight = 0.15f;

        [Tooltip("Bobs per second.")]
        [Min(0f)] public float bobSpeed = 1.5f;

        [Tooltip("Optional prefab spawned where it stood.")]
        public GameObject collectedEffect;

        [Header("Gift")]
        [Tooltip("What the wizard gets here. Knowledge goes straight into the purse, to be " +
                 "spent at a shop stop. A Heart is added to their health. Either way the pickup " +
                 "stays taken, even after quitting, until the wizard dies - death wipes " +
                 "everything, and it is back. A Potion is kept for good, deaths included, and " +
                 "finding every one gives a golden heart forever. Use the Potion prefab, and " +
                 "give each one its own Id. A Spell teaches the spell below and puts it on the " +
                 "first free button; it is the only way to learn one. Use the Spell Pickup " +
                 "prefab.")]
        public Gift gives = Gift.Knowledge;

        [Tooltip("Spells only. The spell this teaches: drag it in from Assets/Abilities. In " +
                 "the editor, choosing one puts that spell's icon on the Art child's Sprite " +
                 "Renderer, where you can still swap it for any sprite you like.")]
        public Ability spell;

        [Tooltip("How many, for Knowledge and Hearts; a Potion is always one. For Knowledge, how " +
                 "much goes into the purse. For a Heart, the " +
                 "hearts added to the wizard's health, so the hat takes longer to wear down. " +
                 "They are healed on the spot.")]
        [FormerlySerializedAs("hearts")]
        [Min(1)] public int amount = 1;

        [Tooltip("Hearts and Spells. Knowledge given instead when the wizard already has as many " +
                 "hearts as they can ever get, or already knows the spell. Never leave a player " +
                 "standing over dead loot.")]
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
                Debug.LogWarning($"'{name}' gives a Spell but its Spell slot is empty, so it " +
                                 "gave nothing. Drag a spell in from Assets/Abilities.", this);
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

        public enum Gift
        {
            Knowledge,
            Heart,
            Potion,
            Spell,
        }
    }
}
