using System;
using UnityEditor;
using UnityEngine;

namespace Kibir.EditorTools
{
    /// <summary>Bir component'in inspector'daki [SerializeField] alanlarını koddan doldurur.</summary>
    public static class FieldWriter
    {
        public static void SetReference(Component target, string field, UnityEngine.Object value)
        {
            if (value == null) throw new ArgumentNullException(field, $"[Kibir] {target.GetType().Name}.{field} için değer yok.");
            Write(target, field, property => property.objectReferenceValue = value);
        }

        public static void SetReferences(Component target, string field, UnityEngine.Object[] values)
        {
            Write(target, field, property =>
            {
                property.arraySize = values.Length;
                for (int i = 0; i < values.Length; i++)
                {
                    property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
                }
            });
        }

        public static void SetInt(Component target, string field, int value)
        {
            Write(target, field, property => property.intValue = value);
        }

        public static void SetBool(Component target, string field, bool value)
        {
            Write(target, field, property => property.boolValue = value);
        }

        public static void SetVector(Component target, string field, Vector2 value)
        {
            Write(target, field, property => property.vector2Value = value);
        }

        public static void SetLayerMask(Component target, string field, string layerName)
        {
            Write(target, field, property => property.intValue = 1 << ProjectSettingsSetup.LayerIndex(layerName));
        }

        private static void Write(Component target, string field, Action<SerializedProperty> write)
        {
            SerializedObject serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                throw new InvalidOperationException($"[Kibir] {target.GetType().Name} içinde '{field}' alanı yok.");
            }
            write(property);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
