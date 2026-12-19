using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Kibir.EditorTools
{
    /// <summary>RoomMap'lerden zemini, objeleri ve kamera sınırlarını kurar. Odalar soldan sağa yan yana dizilir.</summary>
    public static class RoomBuilder
    {
        private const int DecorOrder = -5;
        // Süsler biraz karartılır ki oyuncu, düşmanlar ve zemin öne çıksın.
        private static readonly Color DecorTint = new Color(0.9f, 0.9f, 0.93f);
        // Oda tam ekran boyundaysa Cinemachine sınırı tek noktaya çöker ve kamera hiç kaymaz.
        // Yarım pikselden küçük bu pay çökmeyi önler, ekranda görünmez.
        private const float BoundaryMargin = 0.01f;

        /// <returns>Sahneye konan oyuncu.</returns>
        public static GameObject Build(RoomMap[] rooms, Theme theme)
        {
            ThemeTiles tiles = new ThemeTiles(theme);
            Tilemap ground = CreateGround();
            Tilemap surface = CreateSurface(ground);
            GameObject player = null;
            int left = 0;
            foreach (RoomMap room in rooms)
            {
                CreateBoundary(room, left);
                FillGround(ground, surface, tiles, room, left);
                PlaceDecor(room, left);
                PlaceNpcs(room, left);
                GameObject found = PlaceObjects(room, left);
                if (found != null) player = found;
                left += room.Width;
            }
            AddGroundCollider(ground.gameObject);
            return player;
        }

        private static Tilemap CreateGround()
        {
            GameObject grid = new GameObject("Grid");
            grid.AddComponent<Grid>();

            GameObject ground = new GameObject("Ground") { layer = ProjectSettingsSetup.LayerIndex(ProjectSettingsSetup.GroundLayer) };
            ground.transform.SetParent(grid.transform, false);
            Tilemap tilemap = ground.AddComponent<Tilemap>();
            ground.AddComponent<TilemapRenderer>();
            return tilemap;
        }

        /// <summary>Yüzey parçalarının ikinci kopyası; aşağı taşan sarkıtlar alttaki dolgunun önünde görünsün diye. Çarpışması yoktur.</summary>
        private static Tilemap CreateSurface(Tilemap ground)
        {
            GameObject surface = new GameObject("Surface");
            surface.transform.SetParent(ground.transform.parent, false);
            Tilemap tilemap = surface.AddComponent<Tilemap>();
            surface.AddComponent<TilemapRenderer>().sortingOrder = 1;
            return tilemap;
        }

        /// <summary>
        /// Tile'ları tek parça zemine birleştirir; oyuncu tile aralarına takılmaz.
        /// Tile'lar konduktan sonra çağrılmalı, yoksa sahneye boş bir çarpışma şekli kaydedilir.
        /// </summary>
        private static void AddGroundCollider(GameObject ground)
        {
            Rigidbody2D body = ground.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            CompositeCollider2D composite = ground.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
            TilemapCollider2D tileCollider = ground.AddComponent<TilemapCollider2D>();
#if UNITY_2023_1_OR_NEWER
            tileCollider.compositeOperation = Collider2D.CompositeOperation.Merge;
#else
            tileCollider.usedByComposite = true;
#endif
            tileCollider.ProcessTilemapChanges();
            composite.GenerateGeometry();
            if (composite.pathCount == 0) Debug.LogError("[Kibir] Zeminin çarpışma şekli oluşmadı, oyuncu düşer.", ground);
        }

        /// <summary>Kamera sınırı. Üstte HUD şeridi için 8 px fazladan yer vardır (352 + 8 = 360 px).</summary>
        private static void CreateBoundary(RoomMap room, int left)
        {
            GameObject boundary = new GameObject(room.Name)
            {
                layer = ProjectSettingsSetup.LayerIndex(ProjectSettingsSetup.RoomBoundsLayer)
            };
            boundary.transform.position = new Vector3(left, 0f, 0f);

            float bottom = -BoundaryMargin;
            float top = room.Height + KibirPaths.HudHeight + BoundaryMargin;
            float start = -BoundaryMargin;
            float end = room.Width + BoundaryMargin;
            PolygonCollider2D polygon = boundary.AddComponent<PolygonCollider2D>();
            polygon.points = new[]
            {
                new Vector2(start, bottom), new Vector2(start, top), new Vector2(end, top), new Vector2(end, bottom)
            };
            boundary.AddComponent<Room>();
        }

        private static void FillGround(Tilemap ground, Tilemap surface, ThemeTiles tiles, RoomMap room, int left)
        {
            for (int y = 0; y < room.Height; y++)
            {
                for (int x = 0; x < room.Width; x++)
                {
                    if (room.CellAt(x, y) != '#') continue;

                    int cellX = x;
                    int cellY = y;
                    TileBase tile = tiles.Choose(left + x, y, (dx, dy) => room.IsSolid(cellX + dx, cellY + dy));
                    Vector3Int cell = new Vector3Int(left + x, y, 0);
                    ground.SetTile(cell, tile);
                    if (!room.IsSolid(x, y + 1)) surface.SetTile(cell, tile);
                }
            }
        }

        private static void PlaceDecor(RoomMap room, int left)
        {
            foreach (RoomMap.DecorItem item in room.Decor)
            {
                GameObject decor = new GameObject(item.Sprite);
                decor.transform.position = new Vector3(left + item.Feet.x, item.Feet.y, 0f);
                SpriteRenderer renderer = decor.AddComponent<SpriteRenderer>();
                renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{KibirPaths.DecorSprites}/{item.Sprite}.png");
                renderer.sortingOrder = DecorOrder;
                renderer.color = DecorTint;
                if (renderer.sprite == null) Debug.LogError($"[Kibir] Süs çizimi yok: {item.Sprite}", decor);
            }
        }

        private static void PlaceNpcs(RoomMap room, int left)
        {
            foreach (RoomMap.NpcItem item in room.Npcs)
            {
                GameObject npc = Place(item.Prefab, new Vector2(left + item.Feet.x, item.Feet.y));
                if (item.Dialogue != null)
                {
                    FieldWriter.SetReference(npc.GetComponent<Npc>(), "dialogue", DialogueTexts.Load(item.Dialogue));
                }
            }
        }

        private static void PlaceInvisibleWall(Vector2 center)
        {
            GameObject wall = new GameObject("Invisible Wall")
            {
                layer = ProjectSettingsSetup.LayerIndex(ProjectSettingsSetup.GroundLayer)
            };
            wall.transform.position = center;
            wall.AddComponent<BoxCollider2D>().size = Vector2.one;
        }

        /// <returns>Bu odadaki oyuncu; yoksa null.</returns>
        private static GameObject PlaceObjects(RoomMap room, int left)
        {
            GameObject player = null;
            for (int y = 0; y < room.Height; y++)
            {
                for (int x = 0; x < room.Width; x++)
                {
                    Vector2 feet = new Vector2(left + x + 0.5f, y);
                    switch (room.CellAt(x, y))
                    {
                        case 'P':
                            player = Place(KibirPaths.PlayerPrefab, feet);
                            break;
                        case 'D':
                            Place(KibirPaths.DummyPrefab, feet);
                            break;
                        case 'I':
                            PlaceInvisibleWall(feet + new Vector2(0f, 0.5f));
                            break;
                        case 'W':
                            Place(KibirPaths.WalkerPrefab, feet);
                            break;
                        case 'F':
                            Place(KibirPaths.FlyerPrefab, feet);
                            break;
                        case 'C':
                            Place(KibirPaths.CheckpointPrefab, feet);
                            break;
                        case 'K':
                            PlaceStake(feet, room.Height);
                            break;
                        case 'M':
                            PlaceStake(feet, room.Height);
                            Place(KibirPaths.MagicZonePrefab, feet + new Vector2(0f, 1.5f));
                            break;
                        case 'X':
                            int width = room.RunLength(x, y);
                            PlaceHazard(new Vector2(left + x + width * 0.5f, y + 0.5f), width);
                            x += width - 1;
                            break;
                    }
                }
            }
            return player;
        }

        /// <summary>Kazık, konduğu hücreden odanın tavanına kadar uzanır.</summary>
        private static void PlaceStake(Vector2 feet, int roomHeight)
        {
            float length = roomHeight + KibirPaths.HudHeight - feet.y;
            GameObject stake = Place(KibirPaths.StakePrefab, feet + new Vector2(0f, length * 0.5f));
            SpriteRenderer sprite = stake.GetComponent<SpriteRenderer>();
            sprite.size = new Vector2(sprite.size.x, length);
        }

        private static void PlaceHazard(Vector2 center, int width)
        {
            GameObject hazard = Place(KibirPaths.HazardPrefab, center);
            hazard.GetComponent<SpriteRenderer>().size = new Vector2(width, 1f);
            BoxCollider2D box = hazard.GetComponent<BoxCollider2D>();
            box.size = new Vector2(width - 0.2f, box.size.y);
        }

        private static GameObject Place(string prefabPath, Vector2 position)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.position = position;
            return instance;
        }
    }
}
