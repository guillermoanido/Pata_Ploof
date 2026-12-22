using System;
using System.Collections.Generic;
using FallingWizard.Core;
using UnityEngine;

namespace FallingWizard.World
{
    public class WaxCandle : MonoBehaviour
    {
        const float ShortestGap = 0.1f;

        const float LongestFallShown = 30f;

        const float SpoutMarkerRadius = 0.15f;

        static readonly Color SpoutColour = new Color(1f, 0.78f, 0.35f);

        static readonly List<RaycastHit2D> Hits = new List<RaycastHit2D>();

        [Header("Dripping")]
        [Tooltip("The wax drop prefab this candle drips. Empty drips nothing.")]
        public WaxDrop dropPrefab;

        [Tooltip("Seconds from one drop forming to the next.")]
        [Min(ShortestGap)] public float secondsBetweenDrops = 2.5f;

        [Tooltip("Where in its rhythm it starts, as a fraction of the gap between drops.")]
        [Range(0f, 1f)] public float phase = 0f;

        [Tooltip("Seconds it waits after the level begins before dripping, on top of Phase.")]
        [Min(0f)] public float startDelaySeconds = 0f;

        [Tooltip("Where drops form, relative to the candle. Keep it out past any floor.")]
        public Vector2 spoutOffset = new Vector2(0f, -0.5f);

        [NonSerialized] float clock;

        float Interval => Mathf.Max(ShortestGap, secondsBetweenDrops);

        Vector3 Spout => transform.position + (Vector3)spoutOffset;

        void Awake()
        {
            clock = phase * Interval - startDelaySeconds;

            if (dropPrefab == null)
                Debug.LogWarning($"{name}: WaxCandle has no Drop Prefab, so it never drips.",
                                 this);
        }

        void Update()
        {
            clock += Time.deltaTime;

            if (clock < Interval)
                return;

            clock = Mathf.Repeat(clock, Interval);
            Drip();
        }

        void Drip()
        {
            if (dropPrefab != null)
                Instantiate(dropPrefab, Spout, Quaternion.identity);
        }

        void OnDrawGizmosSelected()
        {
            Vector3 spout = Spout;
            float reach = dropPrefab != null ? dropPrefab.maxFallDistance : LongestFallShown;
            Vector3 landing = spout + Vector3.down * reach;

            ContactFilter2D ground = Layers.MakeSolidOnlyFilter(PickGroundLayers());

            if (Physics2D.Raycast(spout, Vector2.down, ground, Hits, reach) > 0)
                landing.y = Hits[0].point.y;

            Gizmos.color = SpoutColour;
            Gizmos.DrawWireSphere(spout, SpoutMarkerRadius);
            Gizmos.DrawLine(spout, landing);
        }

        LayerMask PickGroundLayers()
        {
            LayerMask ground = Layers.GroundMask;

            if (dropPrefab != null)
                ground = dropPrefab.groundLayers;

            return ground;
        }
    }
}
