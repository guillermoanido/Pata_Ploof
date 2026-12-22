using System;
using FallingWizard.Player;
using UnityEngine;

namespace FallingWizard.World
{
    public class SteamVent : Hazard
    {
        const float ShortestCycle = 0.1f;

        const int BurnDamage = 1;

        const float BurnCooldown = 1f;

        const float SteamRampup = 40f;

        const float FullStrengthOnTheGround = 1f;

        const float PuffSpeed = 4f;

        const float PuffTravel = 1f;

        const float PuffsPerSquareBox = 20f;

        static readonly Color SteamColour = new Color(1f, 0.8f, 0.6f, 0.9f);

        [Header("Timing")]
        [Tooltip("Seconds the pipe sits silent between blasts.")]
        [Min(0f)] [SerializeField] float quietSeconds = 2f;

        [Tooltip("Seconds it sputters harmlessly before it blasts, as the warning; keep it at " +
                 "least 0.5.")]
        [Min(0f)] [SerializeField] float warningSeconds = 0.6f;

        [Tooltip("Seconds the steam blasts and burns; 0 never fires.")]
        [Min(0f)] [SerializeField] float burstSeconds = 1.2f;

        [Tooltip("Where in the cycle it starts, from 0 to 1; stagger vents with 0, 0.33 and " +
                 "0.66.")]
        [Range(0f, 1f)] [SerializeField] float phase = 0f;

        [Header("Steam")]
        [Tooltip("Push while the steam blasts, in boxes per second, like a Wind zone; (0, 0) " +
                 "only burns.")]
        [SerializeField] Vector2 push = Vector2.zero;

        [Tooltip("Child particle system the vent aims and spreads over its trigger while it " +
                 "blasts; empty for none.")]
        [SerializeField] ParticleSystem steam;

        [Header("Look")]
        [Tooltip("Child shown while the vent sits silent, never the vent itself or a parent.")]
        [SerializeField] GameObject quietLook;

        [Tooltip("Child shown while the vent sputters; its clip restarts each time.")]
        [SerializeField] GameObject warningLook;

        [Tooltip("Child shown while the steam blasts; the trigger collider is where it burns.")]
        [SerializeField] GameObject steamLook;

        [NonSerialized] float clock;
        [NonSerialized] bool isShowingWarning;
        [NonSerialized] bool isShowingSteam;

        protected override bool IsDangerousNow => IsBursting;

        protected override bool IsContinuous => true;

        bool IsWarning => IsTimeBetween(quietSeconds, BurstStartsAt);

        bool IsBursting => IsTimeBetween(BurstStartsAt, BurstStartsAt + burstSeconds);

        float CycleLength => Mathf.Max(ShortestCycle, quietSeconds + warningSeconds + burstSeconds);

        float BurstStartsAt => quietSeconds + warningSeconds;

        float TimeIntoCycle => Mathf.Repeat(clock + phase * CycleLength, CycleLength);

        protected override void Reset()
        {
            base.Reset();

            damage = BurnDamage;
            rearmDelay = BurnCooldown;
            affectsRagdolled = true;
            affectsOnStaff = false;
        }

        void OnValidate()
        {
            if (Looks.WouldSwitchOff(this, quietLook) || Looks.WouldSwitchOff(this, warningLook) ||
                Looks.WouldSwitchOff(this, steamLook))
                Debug.LogWarning($"{name}: a look is the vent or its parent; use a child " +
                                 "object.", this);
        }

        protected override void Awake()
        {
            base.Awake();
            AimTheSteam();
            SwitchLooks(IsWarning, IsBursting);
        }

        void Update()
        {
            if (IsAsleep)
                HoldQuiet();
            else
                clock += Time.deltaTime;

            ShowTheRightLook();
        }

        protected override void Affect(PlayerLogic wizard) => Disarm(rearmDelay);

        protected override void OnPlayerInside(PlayerCharacter wizard, float fixedDeltaTime)
        {
            base.OnPlayerInside(wizard, fixedDeltaTime);

            if (IsBursting && push != Vector2.zero && CanAffect(wizard))
                wizard.Logic.Push(push, SteamRampup, FullStrengthOnTheGround);
        }

        void AimTheSteam()
        {
            var column = GetComponent<BoxCollider2D>();

            if (steam == null || column == null)
                return;

            Vector2 way = transform.up;

            ParticleSystem.MainModule main = steam.main;
            main.startLifetime = PuffTravel / PuffSpeed;

            ParticleSystem.VelocityOverLifetimeModule velocity = steam.velocityOverLifetime;
            velocity.x = way.x * PuffSpeed;
            velocity.y = way.y * PuffSpeed;
            velocity.z = 0f;

            FillTheColumn(column);
        }

        void FillTheColumn(BoxCollider2D column)
        {
            ParticleSystem.ShapeModule shape = steam.shape;
            shape.position = column.offset;
            shape.scale = new Vector3(column.size.x, column.size.y, 0f);

            ParticleSystem.EmissionModule emission = steam.emission;
            emission.rateOverTime = column.size.x * column.size.y * PuffsPerSquareBox;
        }

        bool IsTimeBetween(float start, float end)
        {
            float now = TimeIntoCycle;
            return now >= start && now < end;
        }

        void HoldQuiet() => clock = CycleLength * (1f - phase);

        void ShowTheRightLook()
        {
            bool isWarning = IsWarning;
            bool isBursting = IsBursting;

            if (isWarning != isShowingWarning || isBursting != isShowingSteam)
                SwitchLooks(isWarning, isBursting);
        }

        void SwitchLooks(bool isWarning, bool isBursting)
        {
            isShowingWarning = isWarning;
            isShowingSteam = isBursting;

            Looks.Show(quietLook, !isWarning && !isBursting);
            Looks.Show(warningLook, isWarning);
            Looks.Show(steamLook, isBursting);
            ShowSteam(isBursting);
        }

        void ShowSteam(bool isBursting)
        {
            if (steam == null)
                return;

            if (!isBursting)
            {
                steam.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                return;
            }

            steam.Play();
            steam.Emit(CountPuffsInAFullColumn());
        }

        int CountPuffsInAFullColumn() =>
            Mathf.RoundToInt(steam.emission.rateOverTime.constant * steam.main.startLifetime.constant);

        void OnDrawGizmos()
        {
            var column = GetComponent<Collider2D>();

            if (column == null)
                return;

            Gizmos.color = SteamColour;
            Gizmos.DrawWireCube(column.bounds.center, column.bounds.size);
        }
    }
}
