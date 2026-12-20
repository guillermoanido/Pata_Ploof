using FallingWizard.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FallingWizard.World
{
    [RequireComponent(typeof(Collider2D))]
    public class MagicDoor : MonoBehaviour
    {
        const string KeyPrefix = "door";

        [Header("Looks")]
        [Tooltip("Shown while the door is shut. A child object with your door art. Leave it " +
                 "empty for none.")]
        public GameObject closedLook;

        [Tooltip("Shown once Telekinesis has opened the door. A child object again; a play-once " +
                 "clip of it swinging open fits here. Leave it empty and the closed look simply " +
                 "switches off.")]
        public GameObject openLook;

        Collider2D[] solidParts;
        string key;

        public bool IsOpen { get; private set; }

        void Awake()
        {
            key = KeyIn(SceneManager.GetActiveScene().name);
            ShowOpen(false);
            solidParts = GetComponentsInChildren<Collider2D>();
        }

        public string KeyIn(string scene) =>
            SaveKey.For(KeyPrefix, scene, transform.position);

        public bool TryOpen()
        {
            if (IsOpen)
                return false;

            IsOpen = true;

            foreach (Collider2D part in solidParts)
                part.enabled = false;

            ShowOpen(true);
            Progress.MarkTaken(key);
            return true;
        }

        void ShowOpen(bool isOpen)
        {
            if (closedLook != null)
                closedLook.SetActive(!isOpen);

            if (openLook != null)
                openLook.SetActive(isOpen);
        }
    }
}
