using System;
using TNova.Core.Abilities;
using UnityEditor;
using UnityEngine;

namespace TNova.Editor
{
    /// Custom drawer for AbilityInstance:
    /// - Draws the Ability reference
    /// - Auto-creates the correct AbilityData
    /// - Displays only the required fields
    [CustomPropertyDrawer(typeof(AbilityInstance))]
    public class AbilityInstanceDrawer : PropertyDrawer
    {
        // Calculate height dynamically based on AbilityData fields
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

            var abilityProp = property.FindPropertyRelative("ability");
            var dataProp = property.FindPropertyRelative("data");

            // Draw Ability ScriptableObject field
            Rect abilityRect = new Rect(
                position.x,
                position.y,
                position.width,
                EditorGUIUtility.singleLineHeight
            );
            EditorGUI.PropertyField(abilityRect, abilityProp);

            Ability ability = abilityProp.objectReferenceValue as Ability;

            if (ability != null)
            {
                // Ensure AbilityData matches the selected Ability
                Type requiredDataType = ability.GetDataType();

                if (dataProp.managedReferenceValue == null ||
                    dataProp.managedReferenceValue.GetType() != requiredDataType)
                {
                    dataProp.managedReferenceValue =
                        Activator.CreateInstance(requiredDataType);
                }

                // Draw AbilityData fields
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
