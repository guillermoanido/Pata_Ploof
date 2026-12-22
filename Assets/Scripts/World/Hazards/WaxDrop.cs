using System;
using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class WaxDrop : Hazard
    {
        const int BurnDamage = 1;

        const float SlowestFall = 0.5f;

        static readonly List<RaycastHit2D> Hits = new List<RaycastHit2D>();

        [Header("Drip")]
        [Tooltip("Seconds the drop hangs harmlessly before it falls. 0 drops with no warning.")]
        [Min(0f)] public float hangSeconds = 0.5f;

        [Tooltip("Fall speed, in boxes per second, steady.")]
        [Min(SlowestFall)] public float fallSpeed = 6f;

        [Tooltip("How far a drop may fall, in boxes, before it is removed without a splash.")]
        [Min(0f)] public float maxFallDistance = 30f;

        [Tooltip("Layers the drop splashes on. Never add the Player layer.")]
        public LayerMask groundLayers = Layers.GroundMask;

        [Tooltip("Prefab spawned where the drop splashes; it must remove itself. Empty for none.")]
        public GameObject splashEffect;

        [NonSerialized] Rigidbody2D body;
        [NonSerialized] float hungFor;
        [NonSerialized] float distanceFallen;
        [NonSerialized] bool isFalling;
        [NonSerialized] bool isGone;

        protected override bool IsDangerousNow => isFalling;

        protected override bool IsContinuous => true;

        ContactFilter2D GroundFilter => Layers.MakeSolidOnlyFilter(groundLayers);

        protected override void Reset()
        {
            base.Reset();

            damage = BurnDamage;
            affectsOnStaff = true;
            affectsRagdolled = true;

            var dropBody = GetComponent<Rigidbody2D>();
            dropBody.bodyType = RigidbodyType2D.Kinematic;
            dropBody.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        protected override void Awake()
        {
            base.Awake();

            body = GetComponent<Rigidbody2D>();
        }

        void FixedUpdate()
        {
            if (isGone)
                return;

            if (!isFalling)
            {
                HangOneStep();
                return;
            }

            FallOneStep();
        }

        protected override void Affect(PlayerLogic wizard) => Splash(body.position);

        void HangOneStep()
        {
            hungFor += Time.fixedDeltaTime;

            if (hungFor >= hangSeconds)
                isFalling = true;
        }

        void FallOneStep()
        {
            float distance = fallSpeed * Time.fixedDeltaTime;

            if (Physics2D.Raycast(body.position, Vector2.down, GroundFilter, Hits, distance) > 0)
            {
                Splash(Hits[0].point);
                return;
            }

            body.MovePosition(body.position + Vector2.down * distance);
            distanceFallen += distance;

            if (distanceFallen > maxFallDistance)
                Vanish();
        }

        void Splash(Vector2 point)
        {
            if (isGone)
                return;

            if (splashEffect != null)
                Instantiate(splashEffect, point, Quaternion.identity);

            Vanish();
        }

        void Vanish()
        {
            isGone = true;
            isFalling = false;
            Destroy(gameObject);
        }
    }
}
