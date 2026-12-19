using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>
    /// Metinle çizilmiş bir oda. Her harf bir tile (32x32), ilk satır odanın üstüdür:
    /// # zemin, I görünmez duvar, P oyuncu, D antrenman kuklası, X lav, . boşluk,
    /// W yürüyen düşman, F uçan düşman, C checkpoint, K kazık, M büyü sızdıran kazık
    /// </summary>
    public class RoomMap
    {
        public class DecorItem
        {
            public string Sprite;
            public Vector2 Feet;
        }

        public class NpcItem
        {
            public string Prefab;
            public string Dialogue;
            public Vector2 Feet;
        }

        public readonly string Name;
        public readonly int Width;
        public readonly int Height;
        public readonly List<DecorItem> Decor = new List<DecorItem>();
        public readonly List<NpcItem> Npcs = new List<NpcItem>();
        private readonly string[] rows;

        public RoomMap(string name, params string[] rows)
        {
            Name = name;
            Width = rows[0].Length;
            Height = rows.Length;
            this.rows = rows;

            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i].Length != Width)
                {
                    throw new ArgumentException($"[Kibir] {name}: {i + 1}. satır {rows[i].Length} karakter, {Width} olmalı.");
                }
            }
        }

        /// <summary>Oyuncunun arkasına süs koyar.</summary>
        /// <param name="sprite">Sprites/Decor altındaki dosya adı (uzantısız).</param>
        /// <param name="x">Süsün ortası, odanın solundan tile cinsinden.</param>
        /// <param name="y">Süsün altı, odanın tabanından tile cinsinden (zeminin üstü genelde 2).</param>
        public RoomMap With(string sprite, float x, float y)
        {
            Decor.Add(new DecorItem { Sprite = sprite, Feet = new Vector2(x, y) });
            return this;
        }

        /// <summary>Peçeli tüccarı koyar; kılıcı verir.</summary>
        public RoomMap WithMerchant(float x, float y)
        {
            return AddNpc(KibirPaths.MerchantPrefab, null, x, y);
        }

        /// <param name="dialogue">DialogueTexts içindeki konuşma adı.</param>
        public RoomMap WithVillager(float x, float y, string dialogue)
        {
            return AddNpc(KibirPaths.VillagerPrefab, dialogue, x, y);
        }

        private RoomMap AddNpc(string prefab, string dialogue, float x, float y)
        {
            Npcs.Add(new NpcItem { Prefab = prefab, Dialogue = dialogue, Feet = new Vector2(x, y) });
            return this;
        }

        /// <summary>Harita yukarıdan aşağı yazılır, dünyada y aşağıdan yukarı artar.</summary>
        public char CellAt(int x, int y)
        {
            return rows[Height - 1 - y][x];
        }

        /// <summary>Oda dışı dolu sayılır; böylece kenarlarda ve tavanda çimen çizilmez.</summary>
        public bool IsSolid(int x, int y)
        {
            return x < 0 || y < 0 || x >= Width || y >= Height || CellAt(x, y) == '#';
        }

        /// <returns>Aynı harfin bu hücreden sağa doğru kaç kez tekrarlandığı.</returns>
        public int RunLength(int x, int y)
        {
            int length = 1;
            while (x + length < Width && CellAt(x + length, y) == CellAt(x, y)) length++;
            return length;
        }
    }
}
