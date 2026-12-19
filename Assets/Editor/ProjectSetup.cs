using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>
    /// Tools/Kibir menüsü. Kurulumun sırası burada; işi yapan kod yanındaki dosyalarda:
    /// ProjectSettingsSetup (layer, input), PlaceholderArt (geçici çizimler), SpriteSlicer (dilimleme), AnimationBuilder (animasyonlar),
    /// PrefabBuilder (prefab'ler), SceneBuilder (sahneler ve oda haritaları), RoomBuilder (zemin ve oda sınırları),
    /// CameraBuilder (Cinemachine), BackgroundBuilder (arka plan), UrpTools (Pixel Perfect ve ışık).
    /// </summary>
    public static class ProjectSetup
    {
        private const string Title = "Kibir Kurulumu";

        [MenuItem("Tools/Kibir/Setup Project")]
        public static void SetupProject()
        {
            if (!CanRun()) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AskOverwrite(out bool overwrite)) return;

            ProjectSettingsSetup.EnsureLayers();
            CreateFolders();
            PlaceholderArt.CreateMissing();
            SpriteSlicer.ReimportAll();

            // Geçici objeler kullanıcının açık sahnesine karışmasın.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AnimationBuilder.BuildAll();
            DialogueTexts.CreateMissing();
            PrefabBuilder.BuildAll(overwrite);
            SceneBuilder.BuildAll(overwrite);

            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(KibirPaths.TestRoomScene);
            Debug.Log("[Kibir] Kurulum tamam. TestRoom sahnesi açıldı, Play'e basabilirsin.");

            SwitchToOldInput();
        }

        [MenuItem("Tools/Kibir/Reimport Sprites")]
        public static void ReimportSprites()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            AssetDatabase.Refresh();
            int sprites = SpriteSlicer.ReimportAll();
            int clips = AnimationBuilder.BuildAll();
            Debug.Log($"[Kibir] {sprites} sprite dosyası yeniden içe aktarıldı, {clips} animasyona bağlandı.");
        }

        private static bool CanRun()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)
            {
                EditorUtility.DisplayDialog(Title, "Önce Play modundan çık ve derlemenin bitmesini bekle.", "Tamam");
                return false;
            }

            if (!UrpTools.IsUrpReady())
            {
                EditorUtility.DisplayDialog(Title,
                    "Bu projede 2D URP bulunamadı.\n\nUnity Hub'da projeyi \"Universal 2D\" (eski adı \"2D (URP)\") " +
                    "şablonuyla oluşturup Assets klasörünü oraya kopyala.", "Tamam");
                return false;
            }
            return true;
        }

        /// <returns>Kullanıcı vazgeçtiyse false.</returns>
        private static bool AskOverwrite(out bool overwrite)
        {
            overwrite = false;
            if (!File.Exists(KibirPaths.TestRoomScene) && !File.Exists(KibirPaths.PlayerPrefab)) return true;

            int choice = EditorUtility.DisplayDialogComplex(Title,
                "Sahne ve prefab'ler zaten var.\n\n" +
                "Yeniden oluştur: kurulumun ürettiği sahne ve prefab'ler silinip baştan yapılır, " +
                "onlarda elle yaptığın değişiklikler kaybolur.\n" +
                "Koru: sadece eksikler tamamlanır.\n\nÇizimlerine iki durumda da dokunulmaz.",
                "Yeniden oluştur", "Vazgeç", "Koru");
            overwrite = choice == 0;
            return choice != 1;
        }

        private static void CreateFolders()
        {
            foreach (string folder in KibirPaths.Folders)
            {
                Directory.CreateDirectory(folder);
            }
            AssetDatabase.Refresh();
        }

        private static void SwitchToOldInput()
        {
            if (!ProjectSettingsSetup.UseOldInputManager()) return;

            bool restart = EditorUtility.DisplayDialog(Title,
                "Kurulum tamam.\n\nGirdi ayarı eski Input Manager'a çevrildi. Tuşların çalışması için " +
                "Unity'nin bir kez yeniden başlaması gerekiyor.", "Şimdi yeniden başlat", "Sonra");
            if (restart) EditorApplication.OpenProject(Directory.GetCurrentDirectory());
        }
    }
}
