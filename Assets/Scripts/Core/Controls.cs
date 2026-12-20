using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace FallingWizard.Core
{
    public static class Controls
    {
        public const string KeyboardScheme = "Keyboard&Mouse";
        public const string GamepadScheme = "Gamepad";

        const string PausePath = "UI/Pause";
        const string SkipPath = "UI/Skip";
        const string CancelPath = "UI/Cancel";

        const string LoadoutPath = "UI/Loadout";
        const string NavigatePath = "UI/Navigate";
        const string SubmitPath = "UI/Submit";

        const float SmallestMouseMove = 2f;
        const float SmallestMenuTilt = 0.5f;
        const int NoReveal = -1;

        static readonly HashSet<InputAction> WatchedActions = new HashSet<InputAction>();

        static InputAction pause;
        static InputAction skip;
        static InputAction cancel;
        static InputAction loadout;
        static InputAction navigate;
        static InputAction submit;

        static GameObject menuFocus;
        static int revealOnFrame = NoReveal;

        public static event Action SchemeChanged;

        public static string Scheme { get; private set; } = KeyboardScheme;

        public static bool IsUsingKeys { get; private set; }

        public static bool WasPausePressed => pause != null && pause.WasPressedThisFrame();

        public static bool WasSkipPressed => skip != null && skip.WasPressedThisFrame();

        public static bool WasCancelPressed => cancel != null && cancel.WasPressedThisFrame();

        public static bool WasSubmitPressed => submit != null && submit.WasPressedThisFrame();

        public static bool WasLoadoutPressed => loadout != null && loadout.WasPressedThisFrame();

        public static bool WasAnyButtonPressed =>
            WasAButtonPressedOn(Keyboard.current) || WasAButtonPressedOn(Mouse.current) ||
            WasAButtonPressedOn(Gamepad.current);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            WatchedActions.Clear();
            Scheme = Gamepad.current != null && Keyboard.current == null ? GamepadScheme : KeyboardScheme;
            IsUsingKeys = false;
            menuFocus = null;
            revealOnFrame = NoReveal;

            pause = FindAndWatch(PausePath);
            skip = FindAndWatch(SkipPath);
            cancel = FindAndWatch(CancelPath);
            loadout = FindAndWatch(LoadoutPath);
            navigate = FindAndWatch(NavigatePath);
            submit = FindAndWatch(SubmitPath);

            InputSystem.onActionChange -= OnActionChange;
            InputSystem.onActionChange += OnActionChange;
            InputSystem.onDeviceChange -= OnDeviceChange;
            InputSystem.onDeviceChange += OnDeviceChange;
            InputSystem.onAfterUpdate -= WatchTheMenus;
            InputSystem.onAfterUpdate += WatchTheMenus;
        }

        public static InputAction Player(string action) => FindAndWatch($"Player/{action}");

        public static void Focus(GameObject target)
        {
            menuFocus = target;

            EventSystem events = EventSystem.current;

            if (events == null)
                return;

            events.SetSelectedGameObject(null);

            if (IsUsingKeys && target != null)
                events.SetSelectedGameObject(target);
        }

        public static string Glyph(InputAction action) => GlyphFor(action, Scheme);

        public static string GlyphFor(InputAction action, string scheme)
        {
            if (action == null)
                return string.Empty;

            return action.GetBindingDisplayString(
                InputBinding.MaskByGroup(scheme),
                InputBinding.DisplayStringOptions.DontIncludeInteractions);
        }

        public static InputAction Lookup(string path)
        {
            InputActionAsset actions = InputSystem.actions;
            return actions != null ? actions.FindAction(path) : null;
        }

        public static Vector2Int ReadMenuStep()
        {
            if (navigate == null || IsLetterKey(navigate.activeControl))
                return Vector2Int.zero;

            Vector2 tilt = navigate.ReadValue<Vector2>();

            if (tilt.magnitude < SmallestMenuTilt)
                return Vector2Int.zero;

            if (Mathf.Abs(tilt.x) > Mathf.Abs(tilt.y))
                return tilt.x > 0f ? Vector2Int.right : Vector2Int.left;

            return tilt.y > 0f ? Vector2Int.up : Vector2Int.down;
        }

        static bool IsLetterKey(InputControl control) =>
            control is KeyControl key && key.keyCode >= Key.A && key.keyCode <= Key.Z;

        static bool WasAButtonPressedOn(InputDevice device)
        {
            if (device == null)
                return false;

            foreach (InputControl control in device.allControls)
            {
                if (control is ButtonControl button && !button.synthetic && button.wasPressedThisFrame)
                    return true;
            }

            return false;
        }

        static InputAction FindAndWatch(string path)
        {
            if (string.IsNullOrEmpty(path))
                return null;

            InputAction action = Lookup(path);

            if (action == null)
            {
                Debug.LogError($"Input action '{path}' is missing from the project-wide actions asset.");
                return null;
            }

            action.Enable();
            WatchedActions.Add(action);
            return action;
        }

        static void OnActionChange(object subject, InputActionChange change)
        {
            if (change != InputActionChange.ActionPerformed)
                return;

            var action = subject as InputAction;

            if (action == null || !WatchedActions.Contains(action))
                return;

            InputDevice device = action.activeControl != null ? action.activeControl.device : null;
            string nextScheme = PickSchemeFor(device);

            if (nextScheme == Scheme)
                return;

            Scheme = nextScheme;
            SchemeChanged?.Invoke();
        }

        static string PickSchemeFor(InputDevice device)
        {
            if (device is Gamepad)
                return GamepadScheme;

            if (device is Keyboard || device is Mouse)
                return KeyboardScheme;

            return Scheme;
        }

        static void WatchTheMenus()
        {
            EventSystem events = EventSystem.current;

            if (!Application.isPlaying || events == null)
                return;

            if (HasMouseMoved())
            {
                LetGoOfTheKeys(events);
                return;
            }

            if (WasMenuKeyPressed() && (!IsUsingKeys || !IsUsable(events.currentSelectedGameObject)))
            {
                IsUsingKeys = true;
                revealOnFrame = Time.frameCount + 1;
            }

            if (revealOnFrame != NoReveal && Time.frameCount >= revealOnFrame)
                RevealTheSelection(events);
        }

        static bool HasMouseMoved()
        {
            Mouse mouse = Mouse.current;

            if (mouse == null)
                return false;

            return mouse.delta.ReadValue().sqrMagnitude > SmallestMouseMove * SmallestMouseMove ||
                   mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame;
        }

        static void LetGoOfTheKeys(EventSystem events)
        {
            if (!IsUsingKeys)
                return;

            IsUsingKeys = false;
            revealOnFrame = NoReveal;

            if (IsUsable(events.currentSelectedGameObject))
                menuFocus = events.currentSelectedGameObject;

            events.SetSelectedGameObject(null);
        }

        static bool WasMenuKeyPressed() =>
            (navigate != null && navigate.WasPressedThisFrame()) ||
            (submit != null && submit.WasPressedThisFrame());

        static void RevealTheSelection(EventSystem events)
        {
            revealOnFrame = NoReveal;

            if (IsUsable(events.currentSelectedGameObject))
                return;

            if (IsUsable(menuFocus))
            {
                events.SetSelectedGameObject(menuFocus);
                return;
            }

            Selectable top = FindTopButtonOfTheFrontMenu();

            if (top != null)
                events.SetSelectedGameObject(top.gameObject);
        }

        static bool IsUsable(GameObject selected)
        {
            if (selected == null || !selected.activeInHierarchy)
                return false;

            var button = selected.GetComponent<Selectable>();
            return button == null || button.IsInteractable() || IsWiredStop(button);
        }

        static bool IsWiredStop(Selectable button) => button.navigation.mode == Navigation.Mode.Explicit;

        static Selectable FindTopButtonOfTheFrontMenu()
        {
            Selectable best = null;

            foreach (Selectable candidate in Selectable.allSelectablesArray)
            {
                if (candidate.IsInteractable() && candidate.navigation.mode != Navigation.Mode.None &&
                    (best == null || IsBefore(candidate, best)))
                    best = candidate;
            }

            return best;
        }

        static bool IsBefore(Selectable candidate, Selectable best)
        {
            int candidateLayer = MenuLayerOf(candidate);
            int bestLayer = MenuLayerOf(best);

            if (candidateLayer != bestLayer)
                return candidateLayer > bestLayer;

            Vector3 a = candidate.transform.position;
            Vector3 b = best.transform.position;

            return !Mathf.Approximately(a.y, b.y) ? a.y > b.y : a.x < b.x;
        }

        static int MenuLayerOf(Selectable button)
        {
            Canvas canvas = button.GetComponentInParent<Canvas>();
            return canvas != null ? canvas.rootCanvas.sortingOrder : 0;
        }

        static void OnDeviceChange(InputDevice device, InputDeviceChange change)
        {
            bool isLost = change == InputDeviceChange.Removed || change == InputDeviceChange.Disconnected;

            if (device is Gamepad && isLost && Scheme == GamepadScheme)
                Scheme = KeyboardScheme;

            SchemeChanged?.Invoke();
        }
    }
}
