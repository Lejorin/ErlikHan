using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>Layer'lar ve Active Input Handling ayarı. Player ve MainCamera tag'leri Unity'de hazır gelir.</summary>
    public static class ProjectSettingsSetup
    {
        public const string GroundLayer = "Ground";
        public const string PlayerLayer = "Player";
        public const string EnemyLayer = "Enemy";
        public const string RoomBoundsLayer = "RoomBounds";

        private const int FirstFreeLayer = 6;
        private const int LayerCount = 32;
        private const int OldInputManager = 0;
        private const int NewInputSystem = 1;

        public static void EnsureLayers()
        {
            UnityEngine.Object tagManager = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0];
            SerializedObject settings = new SerializedObject(tagManager);
            SerializedProperty layers = settings.FindProperty("layers");

            foreach (string layer in new[] { GroundLayer, PlayerLayer, EnemyLayer, RoomBoundsLayer })
            {
                AddLayer(layers, layer);
            }
            settings.ApplyModifiedPropertiesWithoutUndo();
            DisableRoomBoundsCollisions();
        }

        /// <summary>Kurulum scriptleri layer numarasını buradan alır; layer yoksa sessizce geçmek yerine hata verir.</summary>
        public static int LayerIndex(string layerName)
        {
            int index = LayerMask.NameToLayer(layerName);
            if (index < 0) throw new InvalidOperationException($"[Kibir] '{layerName}' layer'ı bulunamadı.");
            return index;
        }

        /// <returns>Ayar değiştiyse true (Unity yeniden başlatılmalı).</returns>
        public static bool UseOldInputManager()
        {
            PlayerSettings playerSettings = Resources.FindObjectsOfTypeAll<PlayerSettings>().FirstOrDefault();
            SerializedObject settings = playerSettings != null ? new SerializedObject(playerSettings) : null;
            SerializedProperty handler = settings?.FindProperty("activeInputHandler");
            if (handler == null)
            {
                Debug.LogWarning("[Kibir] Girdi ayarı bulunamadı. Elle yap: Edit > Project Settings > Player > " +
                                 "Other Settings > Active Input Handling = Input Manager (Old).");
                return false;
            }

            // "Both" seçiliyse eski girdi zaten çalışır, ona dokunulmaz.
            if (handler.intValue != NewInputSystem) return false;

            handler.intValue = OldInputManager;
            settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return true;
        }

        /// <summary>Oda sınırları trigger değildir; hiçbir şeyle çarpışmamaları çarpışma matrisinden sağlanır.</summary>
        private static void DisableRoomBoundsCollisions()
        {
            int roomBounds = LayerIndex(RoomBoundsLayer);
            for (int layer = 0; layer < LayerCount; layer++)
            {
                Physics2D.IgnoreLayerCollision(roomBounds, layer, true);
            }
            EditorUtility.SetDirty(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);
        }

        private static void AddLayer(SerializedProperty layers, string layerName)
        {
            for (int i = 0; i < layers.arraySize; i++)
            {
                if (layers.GetArrayElementAtIndex(i).stringValue == layerName) return;
            }

            for (int i = FirstFreeLayer; i < layers.arraySize; i++)
            {
                SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(slot.stringValue)) continue;

                slot.stringValue = layerName;
                return;
            }
            throw new InvalidOperationException($"[Kibir] '{layerName}' için boş layer yok.");
        }
    }
}
