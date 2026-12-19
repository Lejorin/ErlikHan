using Unity.Cinemachine;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>Main Camera'yı (Brain + Pixel Perfect) ve oyuncuyu takip eden CinemachineCamera'yı kurar.</summary>
    public static class CameraBuilder
    {
        private const float CameraDistance = 10f;

        /// <summary>Tam bir ekran yüksekliğinin yarısı (360 px = 11.25 birim).</summary>
        public static float HalfHeight => KibirPaths.ScreenHeight * 0.5f / KibirPaths.PixelsPerUnit;
        public static float HalfWidth => KibirPaths.ScreenWidth * 0.5f / KibirPaths.PixelsPerUnit;

        public static void Create(GameObject player, Color skyColor)
        {
            CreateMainCamera(skyColor);
            CreateFollowCamera(player);
        }

        private static void CreateMainCamera(Color skyColor)
        {
            GameObject cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(HalfWidth, HalfHeight, -CameraDistance);

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = HalfHeight;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = skyColor;
            cameraObject.AddComponent<AudioListener>();
            UrpTools.AddPixelPerfectCamera(cameraObject);

            // Oyuncunun interpolasyonlu konumu Update'te hazır olur; kamera ondan sonra hareket etmeli.
            CinemachineBrain brain = cameraObject.AddComponent<CinemachineBrain>();
            brain.UpdateMethod = CinemachineBrain.UpdateMethods.LateUpdate;
            brain.BlendUpdateMethod = CinemachineBrain.BrainUpdateMethods.LateUpdate;
        }

        private static void CreateFollowCamera(GameObject player)
        {
            GameObject cameraObject = new GameObject("Player Camera");
            cameraObject.transform.position = new Vector3(HalfWidth, HalfHeight, -CameraDistance);

            CinemachineCamera follow = cameraObject.AddComponent<CinemachineCamera>();
            follow.Follow = player.transform;
            follow.Lens.OrthographicSize = HalfHeight;

            CinemachinePositionComposer composer = cameraObject.AddComponent<CinemachinePositionComposer>();
            composer.CameraDistance = CameraDistance;
            composer.TargetOffset = new Vector3(0f, 1f, 0f);
            composer.Damping = new Vector3(0.5f, 0.4f, 0f);
            composer.Composition.DeadZone.Enabled = true;
            // Dikey alan geniş: kamera her zıplamada sallanmaz, oyuncu başka yüksekliğe çıkınca takip eder.
            composer.Composition.DeadZone.Size = new Vector2(0.1f, 0.35f);

            // Cinemachine önce PixelPerfect'i, sonra Confiner'ı çalıştırır; sarsıntı ve piksel hizalama en sondadır.
            cameraObject.AddComponent<CinemachinePixelPerfect>();
            CinemachineConfiner2D confiner = cameraObject.AddComponent<CinemachineConfiner2D>();
            confiner.Damping = 0f;
            confiner.SlowingDistance = 0f;

            CinemachineImpulseListener listener = cameraObject.AddComponent<CinemachineImpulseListener>();
            listener.ApplyAfter = CinemachineCore.Stage.Noise;
            listener.ChannelMask = 1;
            listener.Gain = 1f;
            listener.Use2DDistance = true;
            listener.UseCameraSpace = true;
            // Ek titreşim kapalı: pikselleri döndürür ve bulanıklaştırır.
            listener.ReactionSettings.AmplitudeGain = 0f;

            cameraObject.AddComponent<PixelSnapExtension>();

            RoomCamera roomCamera = cameraObject.AddComponent<RoomCamera>();
            FieldWriter.SetReference(roomCamera, "player", player.GetComponent<PlayerMovement>());
        }
    }
}
