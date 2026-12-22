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
        [Tooltip("Child with the door art, shown while the door is shut; empty for none.")]
        [SerializeField] GameObject closedLook;

        [Tooltip("Child shown once Telekinesis opens the door; empty just hides the closed look.")]
        [SerializeField] GameObject openLook;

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
            Looks.Show(closedLook, !isOpen);
            Looks.Show(openLook, isOpen);
        }
    }
}
