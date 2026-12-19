using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>
    /// Eksik çizimlerin yerine düz renkli PNG'ler üretir. Var olan dosyaya asla dokunmaz;
    /// gerçek çizim, aynı isimle üzerine kopyalanarak takılır.
    /// </summary>
    public static class PlaceholderArt
    {
        private static readonly Color32 Clear = new Color32(0, 0, 0, 0);
        private static readonly Color32 White = new Color32(232, 232, 240, 255);
        private static readonly Color32 Blue = new Color32(80, 140, 255, 255);
        private static readonly Color32 Dark = new Color32(30, 28, 40, 255);
        private static readonly Color32 Gold = new Color32(255, 210, 90, 255);
        private static readonly Color32 Hazard = new Color32(190, 60, 200, 255);
        private static readonly Color32 Enemy = new Color32(200, 110, 70, 255);
        private static readonly Color32 BarRed = new Color32(230, 50, 70, 255);
        private static readonly Color32 BarEdge = new Color32(150, 140, 165, 255);

        private static readonly Color32 MerchantRobe = new Color32(88, 50, 120, 255);
        private static readonly Color32 MerchantTrim = new Color32(232, 180, 84, 255);
        private static readonly Color32 VillagerRobe = new Color32(128, 84, 80, 255);
        private static readonly Color32 VillagerTrim = new Color32(90, 56, 60, 255);
        private static readonly Color32 Skin = new Color32(214, 168, 150, 255);
        private static readonly Color32 Walker = new Color32(170, 60, 60, 255);
        private static readonly Color32 Flyer = new Color32(120, 200, 130, 255);
        private static readonly Color32 Stake = new Color32(104, 92, 70, 255);
        private static readonly Color32 StakeLight = new Color32(134, 120, 92, 255);
        private static readonly Color32 Magic = new Color32(255, 200, 80, 150);

        public static void CreateMissing()
        {
            foreach (string strip in PlayerStrips.FrameCounts.Keys)
            {
                CreateIfMissing(PlayerStrips.PathOf(strip), () => DrawPlayerStrip(strip));
            }

            CreateIfMissing(KibirPaths.HazardSprite, DrawHazard);
            CreateIfMissing(KibirPaths.DummySprite, DrawDummy);
            CreateIfMissing(KibirPaths.WalkerSprite, DrawWalker);
            CreateIfMissing(KibirPaths.FlyerSprite, DrawFlyer);
            CreateIfMissing(KibirPaths.MerchantSprite, () => DrawRobe(MerchantRobe, MerchantTrim, true));
            CreateIfMissing(KibirPaths.VillagerSprite, () => DrawRobe(VillagerRobe, VillagerTrim, false));
            CreateIfMissing(KibirPaths.PromptSprite, DrawPrompt);
            CreateIfMissing(KibirPaths.StakeSprite, DrawStake);
            CreateIfMissing(KibirPaths.MagicZoneSprite, DrawMagicZone);
            CreateIfMissing(KibirPaths.HealthBarFrameSprite, DrawHealthBarFrame);
            CreateIfMissing(KibirPaths.HealthBarFillSprite, DrawHealthBarFill);


            AssetDatabase.Refresh();
        }

        private static void CreateIfMissing(string path, Func<Texture2D> draw)
        {
            if (File.Exists(path)) return;

            Texture2D texture = draw();
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
        }

        /// <summary>Gövde + sağa bakan göz + belde kare numarası kadar nokta (hangi kare olduğu belli olsun).</summary>
        private static Texture2D DrawPlayerStrip(string strip)
        {
            int frameCount = PlayerStrips.FrameCounts[strip];
            Texture2D texture = NewTexture(PlayerStrips.FrameWidth * frameCount, PlayerStrips.FrameHeight);
            Color32 color = strip.StartsWith("blue") ? Blue : White;

            for (int frame = 0; frame < frameCount; frame++)
            {
                int left = frame * PlayerStrips.FrameWidth;
                int bodyHeight = 60 - frame % 2 * 2;
                if (strip.EndsWith("walk")) DrawStride(texture, left, frame, bodyHeight, 4, 0, color);
                else if (strip.EndsWith("run")) DrawStride(texture, left, frame, bodyHeight, 10, 8, color);
                else Fill(texture, left + 36, 0, 24, bodyHeight, color);
                Fill(texture, left + 52, bodyHeight - 14, 5, 5, Dark);

                for (int dot = 0; dot <= frame; dot++)
                {
                    Fill(texture, left + 38 + dot * 5, 26, 3, 3, Dark);
                }

                if (strip.EndsWith("attack") && frame == 1) Fill(texture, left + 62, 28, 32, 6, Gold);
                if (strip.EndsWith("special")) Fill(texture, left + 30, 0, 4, 64, strip.StartsWith("blue") ? Blue : Gold);
            }
            return texture;
        }

        /// <summary>Adım atan bacaklar ve (koşarken) öne eğik gövde.</summary>
        private static void DrawStride(Texture2D texture, int left, int frame, int bodyHeight, int stride, int lean, Color32 color)
        {
            const int legHeight = 22;
            int swing = new[] { stride, 0, -stride, 0 }[frame % 4];
            for (int y = 0; y < legHeight; y++)
            {
                int offset = swing * (legHeight - y) / legHeight;
                Fill(texture, left + 39 + offset, y, 7, 1, color);
                Fill(texture, left + 50 - offset, y, 7, 1, color);
            }
            for (int y = legHeight; y < bodyHeight; y++)
            {
                Fill(texture, left + 36 + lean * (y - legHeight) / (bodyHeight - legHeight), y, 24, 1, color);
            }
        }

        private static Texture2D DrawHazard()
        {
            Texture2D texture = NewTexture(32, 32);
            for (int y = 0; y < 16; y++)
            {
                int halfWidth = 4 - y / 4;
                for (int spike = 0; spike < 4; spike++)
                {
                    Fill(texture, spike * 8 + 4 - halfWidth, y, halfWidth * 2, 1, Hazard);
                }
            }
            return texture;
        }

        private static Texture2D DrawDummy()
        {
            Texture2D texture = NewTexture(32, 64);
            Fill(texture, 4, 0, 24, 60, Enemy);
            Fill(texture, 7, 44, 5, 5, Dark);
            return texture;
        }

        private static Texture2D DrawWalker()
        {
            Texture2D texture = NewTexture(32, 32);
            Fill(texture, 3, 4, 26, 20, Walker);
            Fill(texture, 6, 0, 6, 4, Walker);
            Fill(texture, 20, 0, 6, 4, Walker);
            Fill(texture, 21, 15, 5, 5, Dark);
            return texture;
        }

        private static Texture2D DrawFlyer()
        {
            Texture2D texture = NewTexture(32, 32);
            Fill(texture, 9, 8, 14, 14, Flyer);
            Fill(texture, 1, 16, 8, 5, Flyer);
            Fill(texture, 23, 16, 8, 5, Flyer);
            Fill(texture, 17, 14, 4, 4, Dark);
            return texture;
        }

        /// <summary>Üst üste dizilince birleşen 64x64 kazık parçası.</summary>
        /// <summary>Cübbeli insan; tüccarın yüzünde peçe vardır.</summary>
        private static Texture2D DrawRobe(Color32 robe, Color32 trim, bool veiled)
        {
            Texture2D texture = NewTexture(32, 64);
            for (int y = 0; y < 40; y++)
            {
                int halfWidth = 11 - y * 5 / 40;
                Fill(texture, 16 - halfWidth, y, halfWidth * 2, 1, robe);
            }
            Fill(texture, 5, 0, 22, 2, trim);
            Fill(texture, 10, 24, 12, 2, trim);
            Fill(texture, 9, 40, 14, 16, robe);
            Fill(texture, 11, 41, 10, 11, Skin);
            Fill(texture, 17, 47, 2, 2, Dark);
            Fill(texture, 13, 47, 2, 2, Dark);
            if (veiled) Fill(texture, 11, 38, 10, 8, trim);
            return texture;
        }

        /// <summary>Üstünde E yazan tuş.</summary>
        private static Texture2D DrawPrompt()
        {
            Texture2D texture = NewTexture(16, 16);
            Fill(texture, 1, 0, 14, 15, Dark);
            Fill(texture, 2, 2, 12, 12, White);
            Fill(texture, 5, 4, 2, 8, Dark);
            foreach (int y in new[] { 4, 7, 10 }) Fill(texture, 5, y, 6, 2, Dark);
            return texture;
        }

        private static Texture2D DrawStake()
        {
            Texture2D texture = NewTexture(64, 64);
            Fill(texture, 8, 0, 48, 64, Stake);
            Fill(texture, 12, 0, 6, 64, StakeLight);
            Fill(texture, 8, 0, 48, 4, Dark);
            Fill(texture, 28, 20, 8, 28, Gold);
            return texture;
        }

        private static Texture2D DrawMagicZone()
        {
            Texture2D texture = NewTexture(96, 96);
            for (int y = 0; y < 96; y++)
            {
                // Aşağıda geniş, yukarı çıktıkça daralan bulut.
                int halfWidth = Mathf.RoundToInt(44f * Mathf.Cos(y / 96f * Mathf.PI * 0.45f));
                Fill(texture, 48 - halfWidth, y, halfWidth * 2, 1, Magic);
            }
            return texture;
        }

        private static Texture2D DrawHealthBarFrame()
        {
            Texture2D texture = NewTexture(104, 8);
            Fill(texture, 0, 0, 104, 8, BarEdge);
            Fill(texture, 1, 1, 102, 6, Dark);
            return texture;
        }

        private static Texture2D DrawHealthBarFill()
        {
            Texture2D texture = NewTexture(100, 4);
            Fill(texture, 0, 0, 100, 4, BarRed);
            return texture;
        }

        private static Texture2D NewTexture(int width, int height)
        {
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(Enumerable.Repeat(Clear, width * height).ToArray());
            return texture;
        }

        private static void Fill(Texture2D texture, int left, int bottom, int width, int height, Color32 color)
        {
            for (int y = bottom; y < bottom + height; y++)
            {
                for (int x = left; x < left + width; x++)
                {
                    texture.SetPixel(x, y, color);
                }
            }
        }
    }
}
