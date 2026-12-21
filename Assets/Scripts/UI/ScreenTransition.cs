using System;
using UnityEngine;

namespace FallingWizard.UI
{
    public class ScreenTransition : MonoBehaviour
    {
        const string PrefabName = "Screen Transition";

        const string CoverTrigger = "Cover";
        const string UncoverTrigger = "Uncover";
        const string CoveredTag = "Covered";
        const string HiddenTag = "Hidden";

        const int FramesForAScreenToSettle = 2;
        const float LongestFrame = 0.1f;

        [Tooltip("The Animator that plays the fade. The screen is swapped while a state tagged " +
                 "'Covered' plays, and the game carries on once a state tagged 'Hidden' plays, so " +
                 "keep those two tags. How long each part takes and how it looks is in its clips " +
                 "(Assets/Animations/UI).")]
        public Animator fade;

        [Tooltip("A safety net. If the fade has not got where it should after this many seconds - " +
                 "because a state lost its tag, say - the game carries on without it.")]
        [Min(1f)] public float giveUpAfterSeconds = 4f;

        static ScreenTransition instance;

        Action whenCovered;
        Action whenHidden;
        int framesUntilUncover;
        float waited;

        bool IsWaiting => whenCovered != null || whenHidden != null;

        bool IsUncovering => whenHidden != null && whenCovered == null && framesUntilUncover == 0;

        bool IsStillCovered => framesUntilUncover > 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => instance = null;

        void Update()
        {
            if (!IsWaiting)
                return;

            waited += Mathf.Min(Time.unscaledDeltaTime, LongestFrame);

            if (waited > giveUpAfterSeconds)
                GiveUp();
            else
                FollowTheFade(fade.GetCurrentAnimatorStateInfo(0));
        }

        void OnDestroy() => LetGo();

        public static void Cover(Action swap, Action done)
        {
            ScreenTransition transition = Find();

            if (transition == null)
            {
                swap?.Invoke();
                done?.Invoke();
                return;
            }

            transition.StartCovering(swap, done);
        }

        public static void Uncover(Action done)
        {
            ScreenTransition transition = Find();

            if (transition == null)
                done?.Invoke();
            else
                transition.StartUncovering(done);
        }

        static ScreenTransition Find()
        {
            if (instance != null)
                return instance;

            var prefab = Resources.Load<ScreenTransition>(PrefabName);

            if (prefab == null || prefab.fade == null)
                return null;

            instance = Instantiate(prefab);
            DontDestroyOnLoad(instance.gameObject);
            return instance;
        }

        void StartCovering(Action swap, Action done)
        {
            if (IsUncovering)
            {
                whenHidden = () => StartCovering(swap, done);
                return;
            }

            bool isCoveredAlready = IsStillCovered;

            whenCovered = swap;
            whenHidden = done;
            framesUntilUncover = 0;
            waited = 0f;

            fade.ResetTrigger(UncoverTrigger);

            if (!isCoveredAlready)
                fade.SetTrigger(CoverTrigger);
        }

        void StartUncovering(Action done)
        {
            whenHidden = done;
            framesUntilUncover = FramesForAScreenToSettle;
            waited = 0f;
        }

        void FollowTheFade(AnimatorStateInfo state)
        {
            if (whenCovered != null)
            {
                if (state.IsTag(CoveredTag))
                    SwapTheScreen();
            }
            else if (framesUntilUncover > 0)
            {
                CountDownToUncover();
            }
            else if (state.IsTag(HiddenTag))
            {
                LetGo();
            }
        }

        void SwapTheScreen()
        {
            Action swap = whenCovered;
            whenCovered = null;
            framesUntilUncover = FramesForAScreenToSettle;
            waited = 0f;

            try
            {
                swap();
            }
            catch (Exception problem)
            {
                Debug.LogException(problem);
            }
        }

        void CountDownToUncover()
        {
            framesUntilUncover--;

            if (framesUntilUncover == 0)
                fade.SetTrigger(UncoverTrigger);
        }

        void GiveUp()
        {
            Debug.LogWarning("The screen fade did not finish, so the game carried on without it. " +
                             "Check that the Animator on the 'Screen Transition' prefab still has " +
                             $"a state tagged '{CoveredTag}' and one tagged '{HiddenTag}'.", this);

            if (whenCovered != null)
                SwapTheScreen();

            fade.SetTrigger(UncoverTrigger);
            LetGo();
        }

        void LetGo()
        {
            Action done = whenHidden;

            whenCovered = null;
            whenHidden = null;
            framesUntilUncover = 0;
            done?.Invoke();
        }
    }
}
