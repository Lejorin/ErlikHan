using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>Çizimleri yeniden içe aktarır ve SpriteFrames'te yazan dosyaları karelere böler.</summary>
    public static class SpriteSlicer
    {
        /// <returns>İşlenen dosya sayısı.</returns>
        public static int ReimportAll()
        {
            string[] paths = AssetDatabase.FindAssets("t:Texture2D", new[] { KibirPaths.Sprites })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct()
                .ToArray();

            foreach (string path in paths)
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                SpriteFrames format = SpriteFrames.For(path);
                if (format != null) Slice(path, format);
            }
            return paths.Length;
        }

        /// <summary>Bir dosyadaki sprite'ları soldan sağa, yukarıdan aşağı sıralı verir.</summary>
        public static Sprite[] LoadFrames(string path)
        {
            return AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderByDescending(sprite => sprite.rect.y)
                .ThenBy(sprite => sprite.rect.x)
                .ToArray();
        }

        private static void Slice(string path, SpriteFrames format)
        {
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            string stripName = Path.GetFileNameWithoutExtension(path);
            if (!CheckSize(texture, stripName, format)) return;

            SpriteDataProviderFactories factories = new SpriteDataProviderFactories();
            factories.Init();
            ISpriteEditorDataProvider provider = factories.GetSpriteEditorDataProviderFromObject(AssetImporter.GetAtPath(path));
            provider.InitSpriteEditorDataProvider();

            // Aynı isimli karenin kimliği korunur; yoksa çizim değişince animasyon ve prefab bağlantıları kopar.
            Dictionary<string, GUID> existingIds = new Dictionary<string, GUID>();
            foreach (SpriteRect rect in provider.GetSpriteRects())
            {
                existingIds[rect.name] = rect.spriteID;
            }

            int columns = texture.width / format.Width;
            int rows = texture.height / format.Height;
            SpriteRect[] frames = new SpriteRect[columns * rows];
            for (int i = 0; i < frames.Length; i++)
            {
                string frameName = $"{stripName}_{i}";
                frames[i] = new SpriteRect
                {
                    name = frameName,
                    spriteID = existingIds.TryGetValue(frameName, out GUID id) ? id : GUID.Generate(),
                    rect = new Rect(i % columns * format.Width, (rows - 1 - i / columns) * format.Height, format.Width, format.Height),
                    alignment = SpriteAlignment.Custom,
                    pivot = format.Pivot
                };
            }
            provider.SetSpriteRects(frames);

            ISpriteNameFileIdDataProvider nameIds = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            nameIds.SetNameFileIdPairs(frames.Select(frame => new SpriteNameFileIdPair(frame.name, frame.spriteID)).ToList());

            provider.Apply();
            ((AssetImporter)provider.targetObject).SaveAndReimport();
        }

        private static bool CheckSize(Texture2D texture, string stripName, SpriteFrames format)
        {
            if (texture.height % format.Height != 0 || texture.width % format.Width != 0)
            {
                Debug.LogError($"[Kibir] {stripName}: {texture.width}x{texture.height} px. Genişlik {format.Width}'nin, " +
                               $"yükseklik {format.Height}'ün katı olmalı. Dosya dilimlenmedi.", texture);
                return false;
            }

            int frameCount = texture.width / format.Width;
            if (!AssetDatabase.GetAssetPath(texture).StartsWith(KibirPaths.PlayerSprites + "/")) return true;

            if (!PlayerStrips.FrameCounts.TryGetValue(stripName, out int expected))
            {
                Debug.LogWarning($"[Kibir] {stripName}: listede olmayan bir dosya adı (bkz. PlayerStrips.cs).", texture);
            }
            else if (expected != frameCount)
            {
                Debug.LogWarning($"[Kibir] {stripName}: {expected} kare bekleniyordu, dosyada {frameCount} kare var. " +
                                 "Dosyadaki sayı kullanıldı.", texture);
            }
            return true;
        }
    }
}
