using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kibir.EditorTools
{
    /// <summary>Sahneleri aşağıdaki metin haritalarından oluşturur ve Build Settings'e ekler.</summary>
    public static class SceneBuilder
    {
        private const string TemplateScene = KibirPaths.Scenes + "/SampleScene.unity";

        // Bir ekran 20x11 tile'dır.
        private static readonly RoomMap[] IntroRooms =
        {
            new RoomMap("Sky",
                    "I......................................I",
                    "I......................................I",
                    "I......................................I",
                    "I......................................I",
                    "I....................####..............I",
                    "I......................................I",
                    "I..............####.........###........I",
                    "I......................................I",
                    "IP.........##....................##....I",
                    "########################################",
                    "########################################")
                .With("sky_bush_a", 2.6f, 2f).With("sky_tree", 6f, 2f).With("sky_bush_b", 9.4f, 2f)
                .With("sky_crystal", 16.8f, 5f).With("sky_arch", 18f, 2f).With("sky_grass", 22.5f, 7f)
                .With("sky_waterfall", 25.5f, 2f).With("sky_flowers", 28.2f, 2f)
                .With("sky_column_b", 35.8f, 2f).With("sky_light", 37.2f, 2f).With("sky_column_b", 38.6f, 2f)
        };

        // Bölüm 1: düşüş ve tüccar, dövüş ve atlama, ilk büyü sızdıran kazık.
        private static readonly RoomMap[] ChapterOneRooms =
        {
            new RoomMap("Chapter 1 - Fall",
                    "#......................................#",
                    "#......................................#",
                    "#......................................#",
                    "#......................................#",
                    "#.........................###..........#",
                    "#......................................#",
                    "#....................###................",
                    "#.......................................",
                    "#P...............##.....................",
                    "#################################XXX####",
                    "########################################")
                .With("under_tree_a", 4.4f, 2f).With("under_skull", 7.6f, 2f).With("under_column_a", 9.2f, 2f)
                .With("under_brazier", 13.6f, 2f).With("under_rock_a", 16f, 2f).With("under_gate", 25f, 2f)
                .With("under_ribs", 29.6f, 2f).With("under_lantern", 31.8f, 2f).With("under_column_c", 38f, 2f)
                .WithMerchant(11.4f, 2f),
            new RoomMap("Chapter 1 - Hunt",
                    "#......................................#",
                    "#......................................#",
                    "#............................F.........#",
                    "#......................................#",
                    "#..........###.............##..........#",
                    "#......................................#",
                    ".......###.............###..............",
                    "........................................",
                    ".C..#......W............W............##.",
                    "#################XXXX###########XXX#####",
                    "########################################")
                .With("under_column_b", 2.8f, 2f).With("under_tree_b", 6.6f, 2f).With("under_bones", 9.6f, 2f)
                .With("under_lantern", 12.4f, 7f).With("under_lavafall", 23.6f, 2f).With("under_rock_b", 27f, 2f)
                .With("under_crystals", 29.6f, 2f).With("under_brazier", 35.9f, 2f),
            new RoomMap("Chapter 1 - Stake",
                    "#......................................#",
                    "#......................................#",
                    "#.................F............F.......#",
                    "#......................................#",
                    "#..........................###.........#",
                    "#......................................#",
                    "..........###....................###...#",
                    ".......................................#",
                    ".C....##......M...............W........#",
                    "######################XXX###############",
                    "########################################")
                .With("under_chain", 3.4f, 2f).With("under_rock_a", 9.2f, 2f).With("under_arches", 19f, 2f)
                .With("under_crystals", 27f, 2f).With("under_tree_a", 31.4f, 2f).With("under_gate", 36.6f, 2f)
                .WithVillager(18.6f, 2f, DialogueTexts.VillagerWell)
        };

        // Test odaları: ilki 2 ekran genişliğinde, ikincisi 2 ekran yüksekliğinde.
        private static readonly RoomMap[] TestRooms =
        {
            new RoomMap("Room 1",
                "#......................................#",
                "#......................................#",
                "#......................................#",
                "#......................................#",
                "#..............####....................#",
                "#......................................#",
                "#..........###.................###......",
                "#.......................................",
                "#P.......#......D...W........#....M.....",
                "####XXX#################XXX#############",
                "########################################")
                .With("under_skull", 3.2f, 2f).With("under_lantern", 7.9f, 2f).With("under_rock_a", 10.9f, 2f)
                .With("under_tree_a", 13.6f, 2f).With("under_tree_b", 17.4f, 7f).With("under_gate", 20.6f, 2f)
                .With("under_crystals", 28f, 2f).With("under_bones", 31.6f, 2f).With("under_chain", 38f, 2f),
            new RoomMap("Room 2",
                "#..................#",
                "#..................#",
                "#..................#",
                "#.####.............#",
                "#..................#",
                "#.......##.........#",
                "#..................#",
                "#............####..#",
                "#..................#",
                "#........###.......#",
                "#..................#",
                "#..####............#",
                "#..............F...#",
                "#.......##.........#",
                "#..................#",
                "#............####..#",
                "#..................#",
                "........####.......#",
                "...................#",
                ".C....#.......D..K.#",
                "####################",
                "####################")
                .With("under_brazier", 3.4f, 2f).With("under_ribs", 8.4f, 2f).With("under_column_c", 11f, 2f)
                .With("under_lavafall", 15f, 2f).With("under_lantern", 15.6f, 7f).With("under_skull", 4.4f, 11f)
                .With("under_crystals", 15f, 15f).With("under_tree_b", 3.4f, 19f)
                .WithVillager(13f, 2f, DialogueTexts.VillagerSky)
        };

        public static void BuildAll(bool overwrite)
        {
            Build(KibirPaths.IntroScene, overwrite, () =>
            {
                GameObject player = BuildLevel(IntroRooms, Theme.Sky, "A/D: yürü    Shift: koş    Space: zıpla");
                // Intro'da Erlik mavi formdadır ve kılıcı yoktur; sadece hareket öğretilir.
                FieldWriter.SetInt(player.GetComponent<PlayerAnimator>(), "startingForm", (int)PlayerForm.Blue);
                FieldWriter.SetBool(player.GetComponent<PlayerAttack>(), "attackUnlocked", false);
            });

            Build(KibirPaths.ChapterOneScene, overwrite, () =>
            {
                GameObject player = BuildLevel(ChapterOneRooms, Theme.Underworld, "");
                // Kılıcı tüccar verene kadar saldırı kapalı.
                FieldWriter.SetBool(player.GetComponent<PlayerAttack>(), "attackUnlocked", false);
            });

            Build(KibirPaths.TestRoomScene, overwrite, () =>
            {
                GameObject player = BuildLevel(TestRooms, Theme.Underworld,
                    "A/D: yürü    Shift: koş    Space: zıpla    J: saldır    E: konuş    1/2/3: beyaz, mavi, özel");
                AnimationTester tester = new GameObject("Animation Tester").AddComponent<AnimationTester>();
                FieldWriter.SetReference(tester, "player", player.GetComponent<PlayerAnimator>());
            });
        }

        private static void Build(string path, bool overwrite, Action createContent)
        {
            if (!File.Exists(path) || overwrite)
            {
                Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                createContent();
                EditorSceneManager.SaveScene(scene, path);
            }
            AddToBuildSettings(path);
        }

        /// <returns>Sahneye konan oyuncu.</returns>
        private static GameObject BuildLevel(RoomMap[] rooms, Theme theme, string hint)
        {
            UrpTools.AddGlobalLight();
            BackgroundBuilder.Create(theme, rooms.Sum(room => room.Width));
            GameObject player = RoomBuilder.Build(rooms, theme);
            CameraBuilder.Create(player, theme.SkyColor);
            HudBuilder.Create(player.GetComponent<PlayerHealth>(), hint, theme.TextColor);
            return player;
        }
        private static void AddToBuildSettings(string path)
        {
            // Unity şablonunun boş sahnesi ve eski kayıt çıkarılır, sonra sahne sona eklenir.
            EditorBuildSettings.scenes = EditorBuildSettings.scenes
                .Where(scene => scene.path != path && scene.path != TemplateScene)
                .Append(new EditorBuildSettingsScene(path, true))
                .ToArray();
        }
    }
}
