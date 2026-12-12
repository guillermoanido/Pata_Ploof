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

        [Header("Secret")]
        [Tooltip("Ticked, this door hides a secret: opening it is counted beside its level on " +
                 "the Level Select, and it is remembered the way a pickup is - it stays open, " +
                 "even after quitting, until the wizard dies. Unticked, it is a plain door that " +
                 "is shut again every time the level is played. It is remembered by where it " +
                 "stands, so moving it makes it a new secret.")]
        public bool countsAsSecret = true;

        Collider2D[] solidParts;
        string key;

        public bool IsOpen { get; private set; }

        void Awake()
        {
            ShowOpen(false);
            solidParts = GetComponentsInChildren<Collider2D>();
            key = Progress.SpotKey(KeyPrefix, SceneManager.GetActiveScene().name, transform.position);

            if (countsAsSecret && Progress.IsTaken(key))
                Open();
        }

        public bool TryOpen()
        {
            if (IsOpen)
                return false;

            Open();

            if (countsAsSecret)
                Progress.MarkFound(key, SceneManager.GetActiveScene().name, Find.Secret);

            return true;
        }

        void ShowOpen(bool isOpen)
        {
            if (closedLook != null)
                closedLook.SetActive(!isOpen);

            if (openLook != null)
                openLook.SetActive(isOpen);
        }

        void Open()
        {
            IsOpen = true;

            foreach (Collider2D part in solidParts)
                part.enabled = false;

            ShowOpen(true);
        }
    }
}
