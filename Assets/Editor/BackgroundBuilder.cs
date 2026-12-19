using UnityEditor;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>Kameraya yapışık arka planı ve isteğe bağlı parallax katmanlarını kurar (katmanlar sahneden silinebilir).</summary>
    public static class BackgroundBuilder
    {
        public static void Create(Theme theme, float levelWidth)
        {
            CreateLayer("Background", theme.Background("base"), -100, Vector2.one, levelWidth);
            CreateLayer("Parallax Far", theme.Background("far"), -90, new Vector2(0.85f, 0.85f), levelWidth);
            CreateLayer("Parallax Near", theme.Background("near"), -80, new Vector2(0.6f, 0.6f), levelWidth);
        }

        private static void CreateLayer(string name, string spritePath, int order, Vector2 follow, float levelWidth)
        {
            GameObject layer = new GameObject(name);
            layer.transform.position = new Vector3(CameraBuilder.HalfWidth, CameraBuilder.HalfHeight, 0f);

            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
            SpriteRenderer renderer = layer.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sortingOrder = order;

            // Kamera bölümün sonuna gittiğinde katman da ekranı doldurmalı; gerektiği kadar yan yana tekrarlanır.
            float spriteWidth = sprite.rect.width / KibirPaths.PixelsPerUnit;
            float screenWidth = CameraBuilder.HalfWidth * 2f;
            float slide = (levelWidth - screenWidth) * (1f - follow.x);
            int repeatsPerSide = Mathf.CeilToInt(Mathf.Max(0f, slide) / spriteWidth - 0.001f);
            if (repeatsPerSide > 0)
            {
                renderer.drawMode = SpriteDrawMode.Tiled;
                renderer.size = new Vector2(spriteWidth * (1 + 2 * repeatsPerSide), sprite.rect.height / KibirPaths.PixelsPerUnit);
            }

            ParallaxLayer parallax = layer.AddComponent<ParallaxLayer>();
            FieldWriter.SetVector(parallax, "follow", follow);
        }
    }
}
