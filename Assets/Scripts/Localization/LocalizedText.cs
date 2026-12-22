using TMPro;
using UnityEngine;

namespace FallingWizard.Localization
{
    public class LocalizedText : MonoBehaviour
    {
        [Tooltip("The Game Text line this label shows; empty leaves the label to the game.")]
        [SerializeField] string key = "";

        TMP_Text label;

        void Awake()
        {
            label = GetComponent<TMP_Text>();

            if (label == null)
                Debug.LogWarning("Localized Text needs a TextMeshPro text on the same object.", this);
        }

        void OnEnable()
        {
            Loc.Changed += Show;
            Show();
        }

        void OnDisable() => Loc.Changed -= Show;

        void Show()
        {
            if (label == null || string.IsNullOrEmpty(key))
                return;

            label.text = Loc.Get(key);
        }
    }
}
