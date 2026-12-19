using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kibir.EditorTools
{
    /// <summary>
    /// URP'nin kamera ve ışık component'lerini ekler. Tipler adıyla aranır, çünkü PixelPerfectCamera'nın
    /// namespace'i Unity sürümüne göre değişiyor; böylece kod her sürümde derlenir.
    /// </summary>
    public static class UrpTools
    {
        private static readonly string[] PixelPerfectTypes =
        {
            "UnityEngine.Rendering.Universal.PixelPerfectCamera",
            "UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera"
        };

        private static readonly string[] Light2DTypes = { "UnityEngine.Rendering.Universal.Light2D" };

        public static bool IsUrpReady()
        {
            return GraphicsSettings.currentRenderPipeline != null
                && FindType(PixelPerfectTypes) != null
                && FindType(Light2DTypes) != null;
        }

        public static void AddPixelPerfectCamera(GameObject camera)
        {
            Component pixelPerfect = camera.AddComponent(FindType(PixelPerfectTypes));
            Set(pixelPerfect, "assetsPPU", KibirPaths.PixelsPerUnit);
            Set(pixelPerfect, "refResolutionX", KibirPaths.ScreenWidth);
            Set(pixelPerfect, "refResolutionY", KibirPaths.ScreenHeight);
            // 640x360 görüntü her ekran boyutuna sığdırılır; 720p, 1080p, 1440p ve 4K'da tam katıdır.
            Set(pixelPerfect, "cropFrame", "StretchFill");
            Set(pixelPerfect, "gridSnapping", "PixelSnapping");
        }

        /// <summary>2D Renderer'da sahnede ışık yoksa sprite'lar simsiyah görünür.</summary>
        public static void AddGlobalLight()
        {
            GameObject lightObject = new GameObject("Global Light 2D");
            Component light = lightObject.AddComponent(FindType(Light2DTypes));
            Set(light, "lightType", "Global");
            Set(light, "intensity", 1f);

            SerializedObject serialized = new SerializedObject(light);
            SerializedProperty targetLayers = serialized.FindProperty("m_ApplyToSortingLayers");
            if (targetLayers == null) return;

            SortingLayer[] layers = SortingLayer.layers;
            targetLayers.arraySize = layers.Length;
            for (int i = 0; i < layers.Length; i++)
            {
                targetLayers.GetArrayElementAtIndex(i).intValue = layers[i].id;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Type FindType(string[] fullNames)
        {
            return fullNames
                .SelectMany(name => AppDomain.CurrentDomain.GetAssemblies().Select(assembly => assembly.GetType(name)))
                .FirstOrDefault(type => type != null);
        }

        private static void Set(Component target, string propertyName, object value)
        {
            PropertyInfo property = target.GetType().GetProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"[Kibir] {target.GetType().Name}.{propertyName} bu Unity sürümünde yok; inspector'dan ayarla: {value}");
                return;
            }
            property.SetValue(target, property.PropertyType.IsEnum ? Enum.Parse(property.PropertyType, (string)value) : value);
        }
    }
}
