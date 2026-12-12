using System;
using System.Collections.Generic;
using FallingWizard.Core;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class MagicHand : MonoBehaviour
    {
        const float Epsilon = 0.0001f;

        const float Half = 0.5f;

        const float KnotSlack = 0.5f;

        const float NeverAsked = -1f;

        static readonly Color LineColour = new Color(0.42f, 0.75f, 0.38f);
        static readonly Color ReachColour = new Color(0.42f, 0.75f, 0.38f, 0.25f);

        static readonly List<MagicHand> Hanging = new List<MagicHand>();

        static readonly List<RaycastHit2D> Rays = new List<RaycastHit2D>();

        [Header("Vine")]
        [Tooltip("Where the vine is tied, relative to this object. The wizard swings from here, " +
                 "so put it at the ceiling and not at the loose end. This only moves the swing " +
                 "and the top of the rope - place your knot art there yourself.")]
        public Vector2 knotOffset = Vector2.zero;

        [Tooltip("How far the vine hangs, in boxes. A mage is one box tall. Where the ground is " +
                 "closer than this the rope is drawn only as far as the ground, and the wizard " +
                 "cannot swing or climb it through anything solid.")]
        [Min(0.5f)] public float length = 5f;

        [Tooltip("How far it will lean either side of straight down, in degrees. Lower makes a " +
                 "stiff vine that barely swings.")]
        [Range(0f, 89f)] public float maxSwing = 70f;

        [Tooltip("How close the wizard has to be for Mage Hand to reach this vine, in boxes. " +
                 "Measured to the nearest point ON the vine, not to the knot, so a long vine can " +
                 "be caught anywhere along its length. It is also the furthest the hand will " +
                 "pull the wizard to get them onto the rope. This is the ONLY reach number: the " +
                 "Glow Look and the spell both use it, so a glowing hand is always one a press " +
                 "will catch.")]
        [Min(0.5f)] public float grabRange = 2.5f;

        [Header("Look")]
        [Tooltip("A child object switched on only while a press of Mage Hand would catch this " +
                 "vine right now: the spell is in a slot and ready, the wizard is inside Grab " +
                 "Range, and nothing solid is between them and the rope. Off the rest of the " +
                 "time. THIS is the tell - if a player never learns what it means, no vine ever " +
                 "gets used. Fill it with your own glow art or animation. Never put the vine " +
                 "itself here, or it switches itself off. Leave it empty and nothing shows.")]
        public GameObject glowLook;

        [Tooltip("The knot as it looks before anyone has called the vine down - usually the first " +
                 "frame of its animation. A child object, switched off once the vine is called.")]
        public GameObject knotLook;

        [Tooltip("A child object switched on the moment Mage Hand calls the vine down, and kept " +
                 "on while it hangs. Its animation starts as it switches on, so a play-once clip " +
                 "plays the knot lighting up and holds the last frame. Leave it empty for none.")]
        public GameObject calledLook;

        [Header("The Rope")]
        [Tooltip("The vine itself, as a child with your rope art. It is hidden until the wizard " +
                 "calls it down, then stretched from the knot and turned to follow the swing - " +
                 "that is the vine unrolling. Its width is left exactly as you made it.")]
        public SpriteRenderer rope;

        [Tooltip("Seconds the vine takes to unroll once called.")]
        [Min(0f)] public float unrollTime = 0.25f;

        [Tooltip("Once called down it stays down for the rest of the run. Off makes it roll back " +
                 "up the moment it is let go, so every swing has to be called again.")]
        public bool staysDown = true;

        [NonSerialized] float unrolled;
        [NonSerialized] bool isCalledDown;
        [NonSerialized] bool isShowingGlow;
        [NonSerialized] bool isShowingCalled;

        [NonSerialized] float ropeThickness = 1f;

        [NonSerialized] float glowAskedAt = NeverAsked;

        public static IReadOnlyList<MagicHand> All => Hanging;

        public Vector2 Knot => (Vector2)transform.position + knotOffset;

        Vector2 Tail => Knot + Vector2.down * length;

        float Lean => IsBeingRidden ? PlayerCharacter.Instance.Logic.vine.Lean : 0f;

        bool IsAskedToGlow => Mathf.Approximately(glowAskedAt, Time.fixedTime);

        bool IsBeingRidden
        {
            get
            {
                PlayerCharacter wizard = PlayerCharacter.Instance;

                return wizard != null &&
                       wizard.Logic.IsOnVine &&
                       (wizard.Logic.vine.Anchor - Knot).sqrMagnitude < Epsilon;
            }
        }

        void Awake()
        {
            ShowGlowLook(false);
            ShowCalledLook(false);

            if (rope == null)
                return;

            rope.enabled = false;
            ropeThickness = rope.transform.localScale.x;
        }

        void OnEnable() => Hanging.Add(this);

        void Update()
        {
            ShowGlowLookWhenAsked();
            Unroll();

            if (isCalledDown != isShowingCalled)
                ShowCalledLook(isCalledDown);
        }

        void OnDisable() => Hanging.Remove(this);

        public void CallDown()
        {
            isCalledDown = true;

            if (unrollTime <= 0f)
                unrolled = 1f;
        }

        public void RollUp()
        {
            if (staysDown)
                return;

            isCalledDown = false;
            unrolled = 0f;
        }

        public void GlowThisStep() => glowAskedAt = Time.fixedTime;

        public float DistanceTo(Vector2 point)
        {
            Vector2 knotToTail = Tail - Knot;
            float squaredLength = knotToTail.sqrMagnitude;

            if (squaredLength <= Epsilon)
                return Vector2.Distance(point, Knot);

            float along = Mathf.Clamp01(Vector2.Dot(point - Knot, knotToTail) / squaredLength);

            return Vector2.Distance(point, Knot + knotToTail * along);
        }

        public static MagicHand Nearest(Vector2 point, MagicHand skip = null)
        {
            MagicHand closest = null;
            float closestGap = float.MaxValue;

            foreach (MagicHand vine in Hanging)
            {
                if (vine == skip)
                    continue;

                float gap = vine.DistanceTo(point);

                if (gap > vine.grabRange || gap >= closestGap)
                    continue;

                closestGap = gap;
                closest = vine;
            }

            return closest;
        }

        void ShowGlowLookWhenAsked()
        {
            bool asked = IsAskedToGlow;

            if (asked != isShowingGlow)
                ShowGlowLook(asked);
        }

        void ShowGlowLook(bool asked)
        {
            isShowingGlow = asked;

            if (glowLook != null)
                glowLook.SetActive(asked);
        }

        void ShowCalledLook(bool called)
        {
            isShowingCalled = called;

            if (knotLook != null)
                knotLook.SetActive(!called);

            if (calledLook != null)
                calledLook.SetActive(called);
        }

        void Unroll()
        {
            if (rope == null || rope.sprite == null)
                return;

            if (isCalledDown && !staysDown && !IsBeingRidden)
                isCalledDown = false;

            float target = isCalledDown ? 1f : 0f;

            unrolled = unrollTime <= 0f
                ? target
                : Mathf.MoveTowards(unrolled, target, Time.deltaTime / unrollTime);

            rope.enabled = unrolled > Epsilon;

            if (!rope.enabled)
                return;

            Stretch(unrolled, Lean);
        }

        void Stretch(float howFar, float lean)
        {
            Vector2 spriteSize = rope.sprite.bounds.size;

            if (spriteSize.x <= Epsilon || spriteSize.y <= Epsilon)
                return;

            Vector2 direction = DirectionAtLean(lean);
            float hangingLength = Mathf.Min(length * howFar, FindRoomAlong(direction));

            rope.transform.position = Knot + direction * (hangingLength * Half);
            rope.transform.rotation = Quaternion.Euler(0f, 0f, lean);

            rope.transform.localScale =
                new Vector3(ropeThickness, Mathf.Max(Epsilon, hangingLength) / spriteSize.y, 1f);
        }

        Vector2 DirectionAtLean(float lean)
        {
            float leanInRadians = lean * Mathf.Deg2Rad;

            return new Vector2(Mathf.Sin(leanInRadians), -Mathf.Cos(leanInRadians));
        }

        float FindRoomAlong(Vector2 direction)
        {
            if (length <= KnotSlack)
                return length;

            int hits = Physics2D.Raycast(Knot + direction * KnotSlack, direction,
                Layers.MakeSolidOnlyFilter(Layers.GroundMask), Rays, length - KnotSlack);

            return hits > 0 ? KnotSlack + Rays[0].distance : length;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = LineColour;
            Gizmos.DrawLine(Knot, Tail);

            Gizmos.DrawLine(Knot, Knot + DirectionAtLean(-maxSwing) * length);
            Gizmos.DrawLine(Knot, Knot + DirectionAtLean(maxSwing) * length);

            Gizmos.color = ReachColour;
            Gizmos.DrawWireSphere(Tail, grabRange);
            Gizmos.DrawWireSphere(Knot, grabRange);
        }
    }
}
