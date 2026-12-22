using TMPro;
using UnityEngine;

namespace FallingWizard.UI
{
    [CreateAssetMenu(menuName = "Falling Wizard/Game Fonts", fileName = "Game Fonts")]
    public class GameFonts : ScriptableObject
    {
        public const string ResourcePath = "Game Fonts";

        [Tooltip("The font used while Pixel Font is ticked in Settings.")]
        [SerializeField] TMP_FontAsset pixelFont;

        [Tooltip("The font used while Pixel Font is unticked in Settings.")]
        [SerializeField] TMP_FontAsset plainFont;

        public TMP_FontAsset PixelFont => pixelFont;

        public TMP_FontAsset PlainFont => plainFont;
    }
}
