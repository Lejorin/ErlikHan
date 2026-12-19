using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>
    /// Bir bölümün görünüşü. Çizimler ada göre bulunur: "under" için Tiles/under_ground.png, Backgrounds/under_bg_far.png...
    /// </summary>
    public class Theme
    {
        public static readonly Theme Underworld = new Theme("under", new Color32(20, 6, 22, 255), new Color(1f, 1f, 1f, 0.6f));
        public static readonly Theme Sky = new Theme("sky", new Color32(150, 178, 238, 255), new Color(0.25f, 0.18f, 0.4f, 0.9f));

        public readonly string Name;
        public readonly Color SkyColor;
        public readonly Color TextColor;

        private Theme(string name, Color skyColor, Color textColor)
        {
            Name = name;
            SkyColor = skyColor;
            TextColor = textColor;
        }

        /// <summary>18 kare, 32x64: sol uç, 16 orta parça, sağ uç. Yüzey karenin en üstünde, sarkıtlar aşağı taşar.</summary>
        public string GroundSheet => $"{KibirPaths.TileSprites}/{Name}_ground.png";
        /// <summary>64x64 dikişsiz dolgu dokusu (4 tile).</summary>
        public string BodySheet => $"{KibirPaths.TileSprites}/{Name}_body.png";

        public string Background(string layer)
        {
            return $"{KibirPaths.BackgroundSprites}/{Name}_bg_{layer}.png";
        }
    }
}
