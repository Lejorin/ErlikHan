namespace Kibir.EditorTools
{
    /// <summary>Oyuncu animasyonlarının hızı ve tekrarı. Hız değişince Reimport Sprites'a tıkla.</summary>
    public static class PlayerAnimations
    {
        public class State
        {
            public readonly string Name;
            public readonly float FramesPerSecond;
            public readonly bool Loop;

            public State(string name, float framesPerSecond, bool loop)
            {
                Name = name;
                FramesPerSecond = framesPerSecond;
                Loop = loop;
            }
        }

        public const string LandState = "land";

        public static readonly string[] Forms = { "white", "blue" };

        // İsimler dosya adlarıyla aynı: white_idle.png -> idle. Tekrar etmeyenler son karede bekler.
        public static readonly State[] States =
        {
            new State("idle", 6f, true),
            new State("walk", 12f, true),
            new State("run", 16f, true),
            new State("jump", 12f, false),
            new State("fall", 12f, false),
            // 12 fps, PlayerAttack'taki 0.083 sn'lik sürelere denk gelir; birini değiştirirsen diğerini de değiştir.
            new State("attack", 12f, false),
            new State("hurt", 12f, false),
            new State("die", 8f, false),
            new State("special", 8f, true),
            new State(LandState, 12f, false)
        };
    }
}
