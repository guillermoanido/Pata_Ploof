using TMPro;
using UnityEngine;

namespace FallingWizard.UI
{
    [CreateAssetMenu(menuName = "Falling Wizard/Game Fonts", fileName = "Game Fonts")]
    public class GameFonts : ScriptableObject
    {
        public const string ResourcePath = "Game Fonts";

        [Tooltip("The pixel font, used while Pixel Font is ticked in Settings.")]
        public TMP_FontAsset pixelFont;

        [Tooltip("The plain font used while Pixel Font is unticked.")]
        public TMP_FontAsset plainFont;
    }
}
