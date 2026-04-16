using UnityEditor;
using UnityEngine;
using System;
using TNova.Core.Effects;

namespace TNova.Editor
{
    /// Custom drawer for EffectInstance:
    /// - Draws the Effect reference
    /// - Auto-creates the correct EffectData
    /// - Displays only the required fields
    [CustomPropertyDrawer(typeof(EffectInstance))]
    public class EffectInstanceDrawer : PropertyDrawer
    {
        // Calculate height dynamically based on EffectData fields
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var dataProp = property.FindPropertyRelative("data");

            float height = EditorGUIUtility.singleLineHeight + 4;

            if (dataProp != null && dataProp.managedReferenceValue != null)
            {
                height += EditorGUI.GetPropertyHeight(dataProp, true);
            }

            return height;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var effectProp = property.FindPropertyRelative("effect");
            var dataProp = property.FindPropertyRelative("data");

            // Draw Effect ScriptableObject field
            Rect effectRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight
            );
            EditorGUI.PropertyField(effectRect, effectProp);

            Effect effect = effectProp.objectReferenceValue as Effect;

            if (effect != null)
            {
                // Ensure EffectData matches the selected Effect
                Type requiredDataType = effect.GetDataType();

                if (dataProp.managedReferenceValue == null ||
                    dataProp.managedReferenceValue.GetType() != requiredDataType)
                {
                    dataProp.managedReferenceValue =
                        Activator.CreateInstance(requiredDataType);
                }

                // Draw EffectData fields
                Rect dataRect = new Rect(
                    position.x,
                    position.y + EditorGUIUtility.singleLineHeight + 4,
                    position.width,
                    EditorGUI.GetPropertyHeight(dataProp, true)
                );
                EditorGUI.PropertyField(dataRect, dataProp, true);
            }

            EditorGUI.EndProperty();
        }
    }
}