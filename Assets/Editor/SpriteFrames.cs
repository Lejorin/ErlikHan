using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>Hangi dosyanın kaça kaçlık karelere bölüneceği. Listede olmayan dosya tek sprite'tır.</summary>
    public class SpriteFrames
    {
        private static readonly SpriteFrames Player =
            new SpriteFrames(PlayerStrips.FrameWidth, PlayerStrips.FrameHeight, new Vector2(0.5f, 0f));
        // Pivot üst 32 px'in ortasında: yüzey hücreye oturur, alttaki 32 px aşağı taşar.
        private static readonly SpriteFrames GroundSheet = new SpriteFrames(32, 64, new Vector2(0.5f, 0.75f));
        private static readonly SpriteFrames BodySheet = new SpriteFrames(32, 32, new Vector2(0.5f, 0.5f));

        public readonly int Width;
        public readonly int Height;
        public readonly Vector2 Pivot;

        private SpriteFrames(int width, int height, Vector2 pivot)
        {
            Width = width;
            Height = height;
            Pivot = pivot;
        }

        /// <returns>Tek sprite olan dosyalar için null.</returns>
        public static SpriteFrames For(string path)
        {
            if (path.StartsWith(KibirPaths.PlayerSprites + "/")) return Player;
            if (!path.StartsWith(KibirPaths.TileSprites + "/")) return null;
            if (path.EndsWith("_ground.png") && !path.EndsWith("/tile_ground.png")) return GroundSheet;
            return path.EndsWith("_body.png") ? BodySheet : null;
        }
    }
}
