using System;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>Prefab'leri ve onların kullandığı küçük asset'leri (fizik materyali) oluşturur.</summary>
    public static class PrefabBuilder
    {
        private const int StakeOrder = -10;
        private const int ZoneOrder = 4;
        private const int NpcOrder = 3;
        private const int EnemyOrder = 5;
        private const int PromptOrder = 20;
        private const int PlayerOrder = 10;

        public static void BuildAll(bool overwrite)
        {
            EnsureNoFriction();

            Build(KibirPaths.PlayerPrefab, overwrite, CreatePlayer);
            Build(KibirPaths.DummyPrefab, overwrite, CreateDummy);
            Build(KibirPaths.HazardPrefab, overwrite, CreateHazard);
            Build(KibirPaths.WalkerPrefab, overwrite, CreateWalker);
            Build(KibirPaths.FlyerPrefab, overwrite, CreateFlyer);
            Build(KibirPaths.StakePrefab, overwrite, CreateStake);
            Build(KibirPaths.MagicZonePrefab, overwrite, CreateMagicZone);
            Build(KibirPaths.CheckpointPrefab, overwrite, CreateCheckpoint);
            Build(KibirPaths.MerchantPrefab, overwrite, CreateMerchant);
            Build(KibirPaths.VillagerPrefab, overwrite, CreateVillager);
        }

        private static void Build(string path, bool overwrite, Func<GameObject> create)
        {
            if (File.Exists(path) && !overwrite) return;

            GameObject temporary = create();
            PrefabUtility.SaveAsPrefabAsset(temporary, path);
            UnityEngine.Object.DestroyImmediate(temporary);
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = new GameObject("Player")
            {
                tag = "Player",
                layer = ProjectSettingsSetup.LayerIndex(ProjectSettingsSetup.PlayerLayer)
            };

            Rigidbody2D body = player.AddComponent<Rigidbody2D>();
            body.freezeRotation = true;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            // Uyuyan gövdede OnTriggerStay2D çalışmaz; duran oyuncu da büyü alanından hasar almalı.
            body.sleepMode = RigidbodySleepMode2D.NeverSleep;

            // 24x60 px, ayaklar (0,0) noktasında.
            BoxCollider2D box = player.AddComponent<BoxCollider2D>();
            box.size = new Vector2(0.75f, 1.875f);
            box.offset = new Vector2(0f, 0.9375f);
            box.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(KibirPaths.NoFriction);

            player.AddComponent<PlayerInputReader>();
            PlayerMovement movement = player.AddComponent<PlayerMovement>();
            PlayerHealth health = player.AddComponent<PlayerHealth>();
            PlayerAttack attack = player.AddComponent<PlayerAttack>();
            player.AddComponent<PlayerRespawn>();
            AddHurtShake(player);

            SpriteRenderer bodySprite = AddSprite(player, "Visual", PlayerStrips.PathOf("white_idle"), PlayerOrder);
            PlayerVisual visual = bodySprite.gameObject.AddComponent<PlayerVisual>();
            FieldWriter.SetReference(visual, "body", bodySprite);
            FieldWriter.SetReference(visual, "movement", movement);
            FieldWriter.SetReference(visual, "health", health);

            AddAnimator(player, bodySprite.gameObject);

            FieldWriter.SetLayerMask(movement, "groundMask", ProjectSettingsSetup.GroundLayer);
            FieldWriter.SetLayerMask(attack, "targetMask", ProjectSettingsSetup.EnemyLayer);
            return player;
        }

        private static void AddAnimator(GameObject player, GameObject visual)
        {
            RuntimeAnimatorController white = LoadForm("white");
            Animator animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = white;

            PlayerAnimator playerAnimator = player.AddComponent<PlayerAnimator>();
            FieldWriter.SetReference(playerAnimator, "animator", animator);
            FieldWriter.SetReference(playerAnimator, "whiteForm", white);
            FieldWriter.SetReference(playerAnimator, "blueForm", LoadForm("blue"));
        }

        private static RuntimeAnimatorController LoadForm(string form)
        {
            return AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AnimationBuilder.OverridePath(form));
        }

        private static void AddHurtShake(GameObject player)
        {
            CinemachineImpulseSource source = player.AddComponent<CinemachineImpulseSource>();
            source.DefaultVelocity = new Vector3(0.6f, -0.8f, 0f);
            CinemachineImpulseDefinition shake = source.ImpulseDefinition;
            shake.ImpulseChannel = 1;
            shake.ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            shake.ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Explosion;
            shake.ImpulseDuration = 0.25f;
            player.AddComponent<PlayerHurtShake>();
        }

        private static GameObject CreateDummy()
        {
            GameObject dummy = new GameObject("TrainingDummy")
            {
                layer = ProjectSettingsSetup.LayerIndex(ProjectSettingsSetup.EnemyLayer)
            };
            BoxCollider2D box = dummy.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.75f, 1.875f);
            box.offset = new Vector2(0f, 0.9375f);

            TrainingDummy script = dummy.AddComponent<TrainingDummy>();
            FieldWriter.SetReference(script, "body", AddSprite(dummy, "Visual", KibirPaths.DummySprite, EnemyOrder));
            return dummy;
        }

        /// <summary>1x1 tile; SceneBuilder yan yana gelenleri tek parça halinde genişletir.</summary>
        private static GameObject CreateHazard()
        {
            GameObject hazard = new GameObject("Hazard");
            BoxCollider2D box = hazard.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.8f, 0.4f);
            box.offset = new Vector2(0f, -0.3f);
            hazard.AddComponent<ContactDamage>();

            SpriteRenderer sprite = hazard.AddComponent<SpriteRenderer>();
            sprite.sprite = LoadSprite(KibirPaths.HazardSprite);
            sprite.sortingOrder = EnemyOrder;
            sprite.drawMode = SpriteDrawMode.Tiled;
            sprite.size = Vector2.one;
            return hazard;
        }

        private static GameObject CreateWalker()
        {
            GameObject enemy = CreateEnemy("EnemyWalker", KibirPaths.WalkerSprite, 2, out SpriteRenderer sprite);
            WalkingEnemy walking = enemy.AddComponent<WalkingEnemy>();
            FieldWriter.SetReference(walking, "body", sprite);
            FieldWriter.SetLayerMask(walking, "groundMask", ProjectSettingsSetup.GroundLayer);
            return enemy;
        }

        private static GameObject CreateFlyer()
        {
            GameObject enemy = CreateEnemy("EnemyFlyer", KibirPaths.FlyerSprite, 1, out SpriteRenderer sprite);
            FieldWriter.SetReference(enemy.AddComponent<FlyingEnemy>(), "body", sprite);
            return enemy;
        }

        /// <summary>Düşmanların ortak kısmı: 32x32 sprite, temas hasarı ve can.</summary>
        private static GameObject CreateEnemy(string name, string spritePath, int health, out SpriteRenderer sprite)
        {
            GameObject enemy = new GameObject(name)
            {
                layer = ProjectSettingsSetup.LayerIndex(ProjectSettingsSetup.EnemyLayer)
            };
            Rigidbody2D body = enemy.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;

            BoxCollider2D box = enemy.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.8f, 0.8f);
            box.offset = new Vector2(0f, 0.45f);
            enemy.AddComponent<ContactDamage>();

            sprite = AddSprite(enemy, "Visual", spritePath, EnemyOrder);
            EnemyHealth enemyHealth = enemy.AddComponent<EnemyHealth>();
            FieldWriter.SetInt(enemyHealth, "maxHealth", health);
            FieldWriter.SetReference(enemyHealth, "body", sprite);
            return enemy;
        }

        /// <summary>Kazık sadece görüntüdür: kırılmaz, oyuncuyla etkileşmez. Boyunu RoomBuilder odaya göre uzatır.</summary>
        private static GameObject CreateStake()
        {
            GameObject stake = new GameObject("Stake");
            SpriteRenderer sprite = stake.AddComponent<SpriteRenderer>();
            sprite.sprite = LoadSprite(KibirPaths.StakeSprite);
            sprite.sortingOrder = StakeOrder;
            sprite.drawMode = SpriteDrawMode.Tiled;
            sprite.size = sprite.sprite.rect.size / KibirPaths.PixelsPerUnit;
            return stake;
        }

        private static GameObject CreateMagicZone()
        {
            GameObject zone = new GameObject("MagicZone");
            SpriteRenderer sprite = zone.AddComponent<SpriteRenderer>();
            sprite.sprite = LoadSprite(KibirPaths.MagicZoneSprite);
            sprite.sortingOrder = ZoneOrder;
            zone.AddComponent<PulseAlpha>();

            BoxCollider2D box = zone.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(2.6f, 2.8f);
            FieldWriter.SetBool(zone.AddComponent<ContactDamage>(), "knockback", false);
            return zone;
        }

        /// <summary>Görünmez, kapı yüksekliğinde bir alan.</summary>
        private static GameObject CreateCheckpoint()
        {
            GameObject checkpoint = new GameObject("Checkpoint");
            BoxCollider2D box = checkpoint.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1f, 3f);
            box.offset = new Vector2(0f, 1.5f);
            checkpoint.AddComponent<Checkpoint>();
            return checkpoint;
        }

        private static GameObject CreateMerchant()
        {
            // Alan geniş ve yüksek: oyuncu üstünden atlayıp kılıçsız geçemesin.
            GameObject merchant = CreateNpc("Merchant", KibirPaths.MerchantSprite, new Vector2(4f, 9f), out Npc npc);
            merchant.AddComponent<SwordGift>();
            FieldWriter.SetBool(npc, "talksFirst", true);
            FieldWriter.SetReference(npc, "dialogue", DialogueTexts.Load(DialogueTexts.MerchantFirst));
            FieldWriter.SetReference(npc, "repeatDialogue", DialogueTexts.Load(DialogueTexts.MerchantRepeat));
            return merchant;
        }

        private static GameObject CreateVillager()
        {
            GameObject villager = CreateNpc("Villager", KibirPaths.VillagerSprite, new Vector2(3f, 2f), out Npc npc);
            FieldWriter.SetReference(npc, "dialogue", DialogueTexts.Load(DialogueTexts.VillagerWell));
            return villager;
        }

        private static GameObject CreateNpc(string name, string spritePath, Vector2 talkArea, out Npc npc)
        {
            GameObject character = new GameObject(name);
            BoxCollider2D box = character.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = talkArea;
            box.offset = new Vector2(0f, talkArea.y * 0.5f);

            SpriteRenderer body = AddSprite(character, "Visual", spritePath, NpcOrder);
            SpriteRenderer prompt = AddSprite(character, "Prompt", KibirPaths.PromptSprite, PromptOrder);
            prompt.transform.localPosition = new Vector3(0f, 2.4f, 0f);

            npc = character.AddComponent<Npc>();
            FieldWriter.SetReference(npc, "body", body);
            FieldWriter.SetReference(npc, "prompt", prompt.gameObject);
            return character;
        }

        private static SpriteRenderer AddSprite(GameObject parent, string name, string spritePath, int order)
        {
            GameObject child = new GameObject(name);
            child.transform.SetParent(parent.transform, false);
            SpriteRenderer renderer = child.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(spritePath);
            renderer.sortingOrder = order;
            return renderer;
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = SpriteSlicer.LoadFrames(path).FirstOrDefault();
            if (sprite == null) Debug.LogError($"[Kibir] {path} içinde sprite bulunamadı.");
            return sprite;
        }

        private static void EnsureNoFriction()
        {
            if (File.Exists(KibirPaths.NoFriction)) return;

            // Sürtünme olursa oyuncu duvara doğru yürürken havada asılı kalır.
            PhysicsMaterial2D material = new PhysicsMaterial2D("NoFriction") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(material, KibirPaths.NoFriction);
        }
    }
}
