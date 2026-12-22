using System;
using System.Collections.Generic;
using FallingWizard.Core;
using UnityEngine;

namespace FallingWizard.World
{
    public class WaxCandle : MonoBehaviour
    {
        const float ShortestGap = 0.1f;

        const float SpoutMarkerRadius = 0.15f;

        static readonly Color SpoutColour = new Color(1f, 0.78f, 0.35f);

        static readonly List<RaycastHit2D> Hits = new List<RaycastHit2D>();

        [Header("Drip")]
        [Tooltip("The wax drop prefab this candle drips; empty drips nothing.")]
        [SerializeField] WaxDrop dropPrefab;

        [Tooltip("Seconds from one drop forming to the next.")]
        [Min(ShortestGap)] [SerializeField] float secondsBetweenDrops = 2.5f;

        [Header("Timing")]
        [Tooltip("Where in its rhythm it starts, as a fraction of the gap between drops.")]
        [Range(0f, 1f)] [SerializeField] float phase = 0f;

        [Tooltip("Seconds it waits after the level begins before dripping, on top of Phase.")]
        [Min(0f)] [SerializeField] float startDelaySeconds = 0f;

        [Header("Placement")]
        [Tooltip("Where drops form, relative to the candle; keep it out past any floor.")]
        [SerializeField] Vector2 spoutOffset = new Vector2(0f, -0.5f);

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
            Vector3 landing = spout + Vector3.down * WaxDrop.MaxFallDistance;

            ContactFilter2D ground = Layers.MakeSolidOnlyFilter(Layers.GroundMask);

            if (Physics2D.Raycast(spout, Vector2.down, ground, Hits, WaxDrop.MaxFallDistance) > 0)
                landing.y = Hits[0].point.y;

            Gizmos.color = SpoutColour;
            Gizmos.DrawWireSphere(spout, SpoutMarkerRadius);
            Gizmos.DrawLine(spout, landing);
        }
    }
}
