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

        const float FullTurn = 360f;

        const int OutlineCorners = 48;

        const int OutlineHalvings = 12;

        static readonly Color SwingColour = new Color(0.42f, 0.75f, 0.38f, 0.5f);
        static readonly Color NextColour = new Color(0.3f, 1f, 0.45f);
        static readonly Color InReachColour = new Color(0.95f, 0.85f, 0.3f);
        static readonly Color OutOfReachColour = new Color(0.95f, 0.35f, 0.3f, 0.3f);

        static readonly List<MagicHand> Hanging = new List<MagicHand>();

        [Header("Vine")]
        [Tooltip("Where the vine is tied, relative to this object. The wizard swings from here, " +
                 "so put it at the ceiling and not at the loose end. This only moves the swing " +
                 "and the top of the rope - place your knot art there yourself.")]
        public Vector2 knotOffset = Vector2.zero;

        [Tooltip("How far the vine hangs, in boxes. A mage is one box tall.")]
        [Min(0.5f)] public float length = 5f;

        [Tooltip("How far it will lean either side of straight down, in degrees. Lower makes a " +
                 "stiff vine that barely swings.")]
        [Range(0f, 89f)] public float maxSwing = 70f;

        [Header("Grasp")]
        [Tooltip("How far from its swing THIS hand catches the wizard, in boxes: the size of the " +
                 "yellow outline drawn around it with Gizmos on. 0 uses the Grasp Range on the " +
                 "Mage Hand spell, like every other hand.")]
        [Range(0f, MageHandAbility.LongestGrasp)] public float graspRange = 0f;

        [Header("Look")]
        [Tooltip("A child object switched on only while pressing Mage Hand would catch THIS hand, " +
                 "and off the rest of the time. THIS is the tell - if a player never learns " +
                 "what it means, no vine ever gets used. Fill it with your own glow art or " +
                 "animation. Never put the vine itself here, or it switches itself off. Leave it " +
                 "empty and nothing shows.")]
        public GameObject glowLook;

        [Tooltip("The spell that catches this hand - Mage Hand. The Glow Look asks it whether a " +
                 "press would work right now, so nothing glows until the spell is bought and in a " +
                 "slot, and the glow never teaches a spell the player cannot use yet. Its Grasp " +
                 "Range is the outline drawn around the hand with Gizmos on, unless this hand " +
                 "has its own. Leave it empty and this hand never glows.")]
        public MageHandAbility shownOnceLearned;

        [Tooltip("The knot as it looks before anyone has called the vine down - usually the first " +
                 "frame of its animation. A child object, switched off once the vine is called.")]
        public GameObject knotLook;

        [Tooltip("A child object switched on the moment Mage Hand calls the vine down, and kept " +
                 "on while it hangs. Its animation starts as it switches on, so a play-once clip " +
                 "plays the knot lighting up and holds the last frame. Leave it empty for none.")]
        public GameObject calledLook;

        [Header("The Rope")]
        [Tooltip("The vine itself, as a child with your rope art. It is hidden until the wizard " +
                 "calls it down, then stretched from the knot to the wizard and turned to follow " +
                 "them. Its width is left exactly as you made it.")]
        public SpriteRenderer rope;

        [Tooltip("How far below the knot the rope comes out, in boxes, so it starts in the hand " +
                 "that holds it instead of covering your knot art.")]
        [Min(0f)] public float ropeStart = 0.2f;

        [Tooltip("Seconds the vine takes to shoot out to the wizard once called. Keep it shorter " +
                 "than the wizard's Reel Seconds (Logic > Vine), or they are pulled in by a vine " +
                 "that has not reached them yet.")]
        [Min(0f)] public float unrollTime = 0.08f;

        [Tooltip("Seconds the vine takes to swing back and hang straight after it is let go.")]
        [Min(0.01f)] public float settleTime = 0.35f;

        [Tooltip("Once called down it stays down for the rest of the run. Off makes it roll back " +
                 "up the moment it is let go, so every swing has to be called again.")]
        public bool staysDown = true;

        [NonSerialized] bool isCalledDown;
        [NonSerialized] bool isShowingGlow;
        [NonSerialized] bool isShowingCalled;

        [NonSerialized] bool wasRidden;
        [NonSerialized] float unrolled;
        [NonSerialized] Vector2 tip;
        [NonSerialized] Vector2 tipWhenCaught;

        [NonSerialized] float ropeLength;
        [NonSerialized] float lean;
        [NonSerialized] float leanSpeed;
        [NonSerialized] float stretchSpeed;

        [NonSerialized] float ropeThickness = 1f;

        static PlayerCharacter wizardInTheScene;

        public static IReadOnlyList<MagicHand> All => Hanging;

        public Vector2 Knot => (Vector2)transform.position + knotOffset;

        public bool IsBeingRidden
        {
            get
            {
                PlayerCharacter wizard = PlayerCharacter.Instance;

                return wizard != null &&
                       wizard.Logic.IsOnVine &&
                       (wizard.Logic.vine.Anchor - Knot).sqrMagnitude < Epsilon;
            }
        }

        bool IsTheOneToGrab
        {
            get
            {
                PlayerCharacter wizard = PlayerCharacter.Instance;

                return wizard != null && shownOnceLearned != null &&
                       shownOnceLearned.FindHandToShow(wizard.Logic) == this;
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
            ShowGlowLookWhenItWouldCatch();
            MoveRope();

            if (isCalledDown != isShowingCalled)
                ShowCalledLook(isCalledDown);
        }

        void OnDisable() => Hanging.Remove(this);

        void ShowGlowLookWhenItWouldCatch()
        {
            bool isNext = IsTheOneToGrab;

            if (isNext != isShowingGlow)
                ShowGlowLook(isNext);
        }

        void ShowGlowLook(bool near)
        {
            isShowingGlow = near;

            if (glowLook != null)
                glowLook.SetActive(near);
        }

        void ShowCalledLook(bool called)
        {
            isShowingCalled = called;

            if (knotLook != null)
                knotLook.SetActive(!called);

            if (calledLook != null)
                calledLook.SetActive(called);
        }

        void MoveRope()
        {
            if (Time.deltaTime <= 0f)
                return;

            bool isRidden = IsBeingRidden;

            if (isRidden)
                ReachForTheWizard(PlayerCharacter.Instance.transform.position);
            else
                SettleBack();

            wasRidden = isRidden;

            DrawRope();
        }

        void ReachForTheWizard(Vector2 wizard)
        {
            if (!wasRidden)
            {
                isCalledDown = true;
                unrolled = 0f;
                tipWhenCaught = tip;
            }

            unrolled = unrollTime <= 0f
                ? 1f
                : Mathf.MoveTowards(unrolled, 1f, Time.deltaTime / unrollTime);

            tip = Vector2.Lerp(tipWhenCaught, wizard, unrolled);

            FollowTip(tip - Knot);
        }

        void FollowTip(Vector2 toTip)
        {
            float leanBefore = lean;

            ropeLength = toTip.magnitude;
            stretchSpeed = 0f;

            if (ropeLength > Epsilon)
                lean = Mathf.Atan2(toTip.x, -toTip.y) * Mathf.Rad2Deg;

            leanSpeed = wasRidden
                ? Mathf.DeltaAngle(leanBefore, lean) / Time.deltaTime
                : 0f;
        }

        void SettleBack()
        {
            if (!staysDown)
                isCalledDown = false;

            float restingLength = isCalledDown ? length : 0f;

            lean = Mathf.SmoothDampAngle(lean, 0f, ref leanSpeed, settleTime);
            ropeLength = Mathf.SmoothDamp(ropeLength, restingLength, ref stretchSpeed, settleTime);

            tip = Knot + DirectionAtLean(lean) * ropeLength;
        }

        void DrawRope()
        {
            if (rope == null || rope.sprite == null)
                return;

            rope.enabled = ropeLength > ropeStart + Epsilon;

            if (rope.enabled)
                Stretch();
        }

        void Stretch()
        {
            Vector2 spriteSize = rope.sprite.bounds.size;

            if (spriteSize.x <= Epsilon || spriteSize.y <= Epsilon)
                return;

            float drawnLength = ropeLength - ropeStart;

            rope.transform.position = Knot + DirectionAtLean(lean) * (ropeStart + drawnLength * Half);
            rope.transform.rotation = Quaternion.Euler(0f, 0f, lean);

            rope.transform.localScale =
                new Vector3(ropeThickness, drawnLength / spriteSize.y, 1f);
        }

        static Vector2 DirectionAtLean(float degrees)
        {
            float leanInRadians = degrees * Mathf.Deg2Rad;

            return new Vector2(Mathf.Sin(leanInRadians), -Mathf.Cos(leanInRadians));
        }

        void OnDrawGizmos()
        {
            if (shownOnceLearned == null || !TryFindWizard(out PlayerLogic wizard))
                return;

            int rank = Application.isPlaying ? wizard.spellbook.RankOf(shownOnceLearned) : 1;
            PlayerLogic.Vine.Hold hold = shownOnceLearned.DescribeHold(this, rank);

            DrawSwing(wizard.vine, hold);

            Gizmos.color = Application.isPlaying ? ChooseReachColour(wizard) : InReachColour;
            DrawOutline(wizard.vine, hold);

            if (Application.isPlaying && wizard.health.IsAlive)
                DrawReachFromWizard(wizard, hold);
        }

        static bool TryFindWizard(out PlayerLogic wizard)
        {
            if (wizardInTheScene == null)
                wizardInTheScene = FindAnyObjectByType<PlayerCharacter>();

            wizard = wizardInTheScene != null ? wizardInTheScene.Logic : null;
            return wizard != null;
        }

        Color ChooseReachColour(PlayerLogic wizard)
        {
            if (IsTheOneToGrab)
                return NextColour;

            return shownOnceLearned.CanTake(wizard, this) ? InReachColour : OutOfReachColour;
        }

        void DrawSwing(PlayerLogic.Vine swing, PlayerLogic.Vine.Hold hold)
        {
            float widest = swing.FindWidestLean(hold);

            Gizmos.color = SwingColour;
            Gizmos.DrawLine(Knot, Knot + Vector2.down * length);
            Gizmos.DrawLine(Knot, Knot + DirectionAtLean(-widest) * length);
            Gizmos.DrawLine(Knot, Knot + DirectionAtLean(widest) * length);
        }

        void DrawOutline(PlayerLogic.Vine swing, PlayerLogic.Vine.Hold hold)
        {
            Vector2 middle = Knot + Vector2.down * (length * Half);
            Vector2 before = FindReachEdge(swing, hold, middle, 0f);

            for (int corner = 1; corner <= OutlineCorners; corner++)
            {
                Vector2 edge = FindReachEdge(swing, hold, middle, corner * FullTurn / OutlineCorners);

                Gizmos.DrawLine(before, edge);
                before = edge;
            }
        }

        static Vector2 FindReachEdge(PlayerLogic.Vine swing, PlayerLogic.Vine.Hold hold,
            Vector2 middle, float degrees)
        {
            Vector2 way = DirectionAtLean(degrees);
            float inside = 0f;
            float outside = hold.Length + hold.Reach;

            for (int i = 0; i < OutlineHalvings; i++)
            {
                float between = (inside + outside) * Half;

                if (swing.DistanceToSwing(hold, middle + way * between) <= hold.Reach)
                    inside = between;
                else
                    outside = between;
            }

            return middle + way * inside;
        }

        void DrawReachFromWizard(PlayerLogic wizard, PlayerLogic.Vine.Hold hold)
        {
            Vector2 from = wizard.movement.Position;

            if (Hanging.Count > 0 && Hanging[0] == this)
            {
                Gizmos.color = InReachColour;
                Gizmos.DrawWireSphere(from, shownOnceLearned.graspRange);
            }

            if (!IsTheOneToGrab || !wizard.vine.TryFindHang(hold, from, out Vector2 hang))
                return;

            Gizmos.color = NextColour;
            Gizmos.DrawLine(from, hang);
            Gizmos.DrawLine(hang, Knot);
        }
    }
}
