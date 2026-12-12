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
                 "spent at a shop stop. A Heart is added to their health. A Potion is a " +
                 "collectible: it gives nothing by itself, and is counted beside its level on " +
                 "the Level Select. Whichever it is, the pickup stays taken, even after " +
                 "quitting, until the wizard dies - death wipes everything, and it is back. " +
                 "The wizard takes it by touching it with their body or their staff, or by " +
                 "casting Telekinesis near it.")]
        public Gift gives = Gift.Knowledge;

        [Tooltip("How many. For Knowledge, how much goes into the purse. For a Heart, the " +
                 "hearts added to the wizard's health, so the hat takes longer to wear down. " +
                 "They are healed on the spot. A Potion ignores this.")]
        [FormerlySerializedAs("hearts")]
        [Min(1)] public int amount = 1;

        [Tooltip("Hearts only. Knowledge given instead when the wizard already has as many " +
                 "hearts as they can ever get. Never leave a player standing over dead loot.")]
        [FormerlySerializedAs("scrapIfFull")]
        [Min(0)] public int knowledgeIfFull = 3;

        [NonSerialized] string key;
        [NonSerialized] Transform visual;
        [NonSerialized] Vector3 restingPoint;
        [NonSerialized] bool isTaken;

        public bool CanBeTaken => isActiveAndEnabled && !isTaken;

        public Find Kind
        {
            get
            {
                if (gives == Gift.Potion)
                    return Find.Potion;

                return TimedReward.Holds(gameObject) ? Find.TimedReward : Find.Reward;
            }
        }

        string Key
        {
            get
            {
                if (key == null)
                    key = BuildKey();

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
                    default:
                        return ScrapPrefix;
                }
            }
        }

        void Awake()
        {
            if (Progress.IsTaken(Key))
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

        public void TakeFor(PlayerLogic wizard)
        {
            if (isTaken || !wizard.health.IsAlive)
                return;

            isTaken = true;

            Give(wizard);
            Progress.MarkFound(Key, SceneManager.GetActiveScene().name, Kind);

            if (collectedEffect != null)
                Instantiate(collectedEffect, transform.position, Quaternion.identity);

            Destroy(gameObject);
        }

        protected override void OnPlayerEntered(PlayerCharacter wizard) => TakeFor(wizard.Logic);

        protected override bool IsTouchedBy(Collider2D other, PlayerCharacter wizard) =>
            base.IsTouchedBy(other, wizard) || other.GetComponentInParent<Staff>() != null;

        string BuildKey()
        {
            string scene = SceneManager.GetActiveScene().name;

            if (!string.IsNullOrEmpty(id))
                return $"{Prefix}{scene}:{id}";

            return Progress.SpotKey(Prefix, scene, transform.position);
        }

        void FindArtToBob()
        {
            var art = GetComponentInChildren<SpriteRenderer>();

            if (art == null || art.transform == transform)
                return;

            visual = art.transform;
            restingPoint = visual.localPosition;
        }

        void Give(PlayerLogic wizard)
        {
            switch (gives)
            {
                case Gift.Heart:
                    GiveHeart(wizard);
                    break;
                case Gift.Knowledge:
                    Progress.AddScrap(amount);
                    break;
            }
        }

        void GiveHeart(PlayerLogic wizard)
        {
            if (!wizard.TryGrowHeart(amount))
                Progress.AddScrap(knowledgeIfFull);
        }

        public enum Gift
        {
            Knowledge,
            Heart,
            Potion,
        }
    }
}
