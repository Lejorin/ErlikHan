namespace Kibir.EditorTools
{
    /// <summary>Kurulum araçlarının kullandığı klasör, dosya ve ölçü sabitleri.</summary>
    public static class KibirPaths
    {
        public const int PixelsPerUnit = 32;
        public const int ScreenWidth = 640;
        public const int ScreenHeight = 360;
        /// <summary>Odanın üstündeki 8 px'lik HUD şeridi (birim).</summary>
        public const float HudHeight = 8f / PixelsPerUnit;

        public const string Sprites = "Assets/Sprites";
        public const string PlayerSprites = Sprites + "/Player";
        public const string EnemySprites = Sprites + "/Enemies";
        public const string BossSprites = Sprites + "/Boss";
        public const string TileSprites = Sprites + "/Tiles";
        public const string BackgroundSprites = Sprites + "/Backgrounds";
        public const string EffectSprites = Sprites + "/Effects";
        public const string DecorSprites = Sprites + "/Decor";
        public const string NpcSprites = Sprites + "/Npc";
        public const string WorldSprites = Sprites + "/World";
        public const string UiSprites = Sprites + "/UI";
        public const string Scenes = "Assets/Scenes";
        public const string Prefabs = "Assets/Prefabs";
        public const string Animations = "Assets/Animations";
        public const string Dialogues = "Assets/Dialogues";

        public const string HazardSprite = TileSprites + "/tile_hazard.png";
        public const string DummySprite = EnemySprites + "/training_dummy.png";
        public const string WalkerSprite = EnemySprites + "/enemy_walker.png";
        public const string FlyerSprite = EnemySprites + "/enemy_flyer.png";
        public const string StakeSprite = WorldSprites + "/stake.png";
        public const string MagicZoneSprite = WorldSprites + "/magic_zone.png";
        public const string MerchantSprite = NpcSprites + "/merchant_veiled.png";
        public const string VillagerSprite = NpcSprites + "/villager.png";
        public const string PromptSprite = UiSprites + "/prompt_e.png";
        public const string HealthBarFrameSprite = UiSprites + "/health_bar_frame.png";
        public const string HealthBarFillSprite = UiSprites + "/health_bar_fill.png";

        public const string NoFriction = Prefabs + "/NoFriction.physicsMaterial2D";
        public const string PlayerPrefab = Prefabs + "/Player.prefab";
        public const string DummyPrefab = Prefabs + "/TrainingDummy.prefab";
        public const string HazardPrefab = Prefabs + "/Hazard.prefab";
        public const string WalkerPrefab = Prefabs + "/EnemyWalker.prefab";
        public const string FlyerPrefab = Prefabs + "/EnemyFlyer.prefab";
        public const string StakePrefab = Prefabs + "/Stake.prefab";
        public const string MagicZonePrefab = Prefabs + "/MagicZone.prefab";
        public const string CheckpointPrefab = Prefabs + "/Checkpoint.prefab";
        public const string MerchantPrefab = Prefabs + "/Merchant.prefab";
        public const string VillagerPrefab = Prefabs + "/Villager.prefab";
        public const string IntroScene = Scenes + "/Intro.unity";
        public const string ChapterOneScene = Scenes + "/Chapter1.unity";
        public const string TestRoomScene = Scenes + "/TestRoom.unity";

        public static readonly string[] Folders =
        {
            PlayerSprites, EnemySprites, BossSprites, TileSprites, BackgroundSprites,
            EffectSprites, DecorSprites, NpcSprites, WorldSprites, UiSprites, Scenes, Prefabs, Animations, Dialogues
        };
    }
}
