using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Kibir.EditorTools
{
    /// <summary>Bir temanın tile'larını oluşturur ve bir hücreye hangisinin geleceğini komşularına bakarak seçer.</summary>
    public class ThemeTiles
    {
        private const int MiddleCount = 16;

        private readonly TileBase leftEnd;
        private readonly TileBase rightEnd;
        private readonly TileBase[] middle = new TileBase[MiddleCount];
        private readonly TileBase[] body;

        public ThemeTiles(Theme theme)
        {
            TileBase[] ground = LoadTiles(theme.GroundSheet, MiddleCount + 2);
            leftEnd = ground[0];
            rightEnd = ground[MiddleCount + 1];
            Array.Copy(ground, 1, middle, 0, MiddleCount);
            body = LoadTiles(theme.BodySheet, 4);
        }

        /// <param name="isSolid">Bu hücreye göre (dx, dy) uzaklıktaki hücre dolu mu?</param>
        public TileBase Choose(int x, int y, Func<int, int, bool> isSolid)
        {
            if (isSolid(0, 1)) return body[x % 2 + (1 - y % 2) * 2];

            bool isPlatform = !isSolid(0, -1);
            if (isPlatform && !isSolid(-1, 0)) return leftEnd;
            if (isPlatform && !isSolid(1, 0)) return rightEnd;
            return middle[x % MiddleCount];
        }

        private static TileBase[] LoadTiles(string sheet, int count)
        {
            Sprite[] sprites = SpriteSlicer.LoadFrames(sheet);
            if (sprites.Length != count)
            {
                throw new InvalidOperationException($"[Kibir] {sheet}: {count} kare olmalı, {sprites.Length} bulundu.");
            }

            string folder = $"{KibirPaths.TileSprites}/{Path.GetFileNameWithoutExtension(sheet)}";
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();

            TileBase[] tiles = new TileBase[count];
            for (int i = 0; i < count; i++)
            {
                string path = $"{folder}/{sprites[i].name}.asset";
                Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
                if (tile == null)
                {
                    tile = ScriptableObject.CreateInstance<Tile>();
                    AssetDatabase.CreateAsset(tile, path);
                }
                tile.sprite = sprites[i];
                // Grid: çarpışma alanı, çizimden bağımsız olarak hep tam 32x32.
                tile.colliderType = Tile.ColliderType.Grid;
                EditorUtility.SetDirty(tile);
                tiles[i] = tile;
            }
            return tiles;
        }
    }
}
