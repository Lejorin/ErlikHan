using UnityEditor;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>
    /// Assets/Sprites altına atılan her çizime import ayarlarını kendiliğinden uygular:
    /// Point filtre, sıkıştırma yok, PPU 32. Kare kare bölünecek dosyalar SpriteFrames'te yazar.
    /// </summary>
    public class SpriteImportRules : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(KibirPaths.Sprites + "/")) return;

            TextureImporter importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMode = (int)(SpriteFrames.For(assetPath) != null ? SpriteImportMode.Multiple : SpriteImportMode.Single);
            settings.spriteAlignment = (int)(StandsOnGround(assetPath) ? SpriteAlignment.BottomCenter : SpriteAlignment.Center);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spritePixelsPerUnit = KibirPaths.PixelsPerUnit;
            settings.filterMode = FilterMode.Point;
            settings.wrapMode = TextureWrapMode.Clamp;
            settings.mipmapEnabled = false;
            settings.alphaIsTransparency = true;
            importer.SetTextureSettings(settings);

            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }

        private static bool StandsOnGround(string path)
        {
            return path.StartsWith(KibirPaths.PlayerSprites + "/")
                || path.StartsWith(KibirPaths.DecorSprites + "/")
                || path.StartsWith(KibirPaths.NpcSprites + "/")
                || path.StartsWith(KibirPaths.EnemySprites + "/")
                || path.StartsWith(KibirPaths.BossSprites + "/");
        }
    }
}
