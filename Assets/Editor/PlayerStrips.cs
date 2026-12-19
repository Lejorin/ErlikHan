using System.Collections.Generic;

namespace Kibir.EditorTools
{
    /// <summary>Oyuncu animasyon şeritlerinin listesi. Kare sayısı değişirse sadece burayı güncelle.</summary>
    public static class PlayerStrips
    {
        public const int FrameWidth = 96;
        public const int FrameHeight = 64;

        /// <summary>Dosya adı (uzantısız) -> kare sayısı.</summary>
        public static readonly Dictionary<string, int> FrameCounts = new Dictionary<string, int>
        {
            { "white_idle", 4 },
            { "white_walk", 6 },
            { "white_run", 6 },
            { "white_jump", 3 },
            { "white_fall", 3 },
            { "white_attack", 3 },
            { "white_hurt", 3 },
            { "white_die", 4 },
            { "white_special", 2 },

            { "blue_idle", 4 },
            { "blue_walk", 4 },
            { "blue_run", 4 },
            { "blue_jump", 4 },
            { "blue_fall", 3 },
            { "blue_attack", 3 },
            { "blue_hurt", 2 },
            { "blue_die", 4 },
            { "blue_special", 3 }
        };

        public static string PathOf(string stripName)
        {
            return $"{KibirPaths.PlayerSprites}/{stripName}.png";
        }
    }
}
