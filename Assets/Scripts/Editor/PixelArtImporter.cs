using UnityEditor;
using UnityEngine;

public class PixelArtImporter : AssetPostprocessor
{
    const string SpritesFolder = "Assets/Art/Sprites/";
    const float PixelsPerUnit = 32f;
    const uint ExtrudeEdges = 1;
    const int MaxTextureSize = 2048;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(SpritesFolder))
            return;

        var importer = (TextureImporter)assetImporter;
        ApplySpriteSettings(importer);
        ApplyCompressionSettings(importer);
    }

    static void ApplySpriteSettings(TextureImporter importer)
    {
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.textureType = TextureImporterType.Sprite;

        if (importer.importSettingsMissing)
            settings.spriteMode = (int)SpriteImportMode.Single;

        settings.spritePixelsPerUnit = PixelsPerUnit;
        settings.spriteMeshType = SpriteMeshType.FullRect;
        settings.spriteExtrude = ExtrudeEdges;
        settings.spriteAlignment = (int)SpriteAlignment.Center;
        settings.spriteGenerateFallbackPhysicsShape = true;
        settings.wrapMode = TextureWrapMode.Clamp;
        settings.filterMode = FilterMode.Point;
        importer.SetTextureSettings(settings);
    }

    static void ApplyCompressionSettings(TextureImporter importer)
    {
        TextureImporterPlatformSettings platform = importer.GetDefaultPlatformTextureSettings();
        platform.maxTextureSize = MaxTextureSize;
        platform.resizeAlgorithm = TextureResizeAlgorithm.Mitchell;
        platform.format = TextureImporterFormat.Automatic;
        platform.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SetPlatformTextureSettings(platform);
    }
}
