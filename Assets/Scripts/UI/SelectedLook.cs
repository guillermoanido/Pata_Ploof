using FallingWizard.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FallingWizard.UI
{
    public class SelectedLook : MonoBehaviour
    {
        [Tooltip("Child shown while this button is selected, usually a frame.")]
        [SerializeField] GameObject look;

        [Tooltip("Also shows the look with keyboard and mouse, not only with a controller.")]
        [SerializeField] bool showWithKeyboard = false;

        bool IsSelected => EventSystem.current != null &&
                           EventSystem.current.currentSelectedGameObject == gameObject;

        bool IsWanted => showWithKeyboard || Controls.Scheme == Controls.GamepadScheme;

        void Awake()
        {
            if (look != null)
                look.SetActive(false);
        }

        void Update()
        {
            if (look != null)
                look.SetActive(IsSelected && IsWanted);
        }

        void OnDisable()
        {
            if (look != null)
                look.SetActive(false);
        }
    }
}
