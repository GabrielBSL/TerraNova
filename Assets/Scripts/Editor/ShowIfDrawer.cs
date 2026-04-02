using TNova.Core.Inspector;
using UnityEditor;
using UnityEngine;

namespace TNova.Editor
{
    /// <summary>
    /// Custom drawer that controls whether a field
    /// is visible or disabled in the Inspector.
    /// </summary>
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;

            bool conditionMet = IsConditionMet(property, showIf);

            // If we are hiding and the condition is false → draw nothing
            if (!conditionMet && !showIf.disableInsteadOfHide)
                return;

            // Disable the field instead of hiding it
            bool previousGUIState = GUI.enabled;
            GUI.enabled = conditionMet || !showIf.disableInsteadOfHide;

            EditorGUI.PropertyField(position, property, label, true);

            GUI.enabled = previousGUIState;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;

            bool conditionMet = IsConditionMet(property, showIf);

            // Returning 0 removes the reserved space in the Inspector
            if (!conditionMet && !showIf.disableInsteadOfHide)
                return 0f;

            // Let Unity calculate the correct height
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        private bool IsConditionMet(SerializedProperty property, ShowIfAttribute showIf)
        {
            // Example property path:
            // "stats.Array.data[0].speed"
            string propertyPath = property.propertyPath;

            // Remove the field name → get the parent path
            int lastDot = propertyPath.LastIndexOf('.');
            string parentPath = lastDot >= 0
                ? propertyPath.Substring(0, lastDot)
                : "";

            // Build the enum's full path
            string enumPath = string.IsNullOrEmpty(parentPath)
                ? showIf.enumFieldName
                : $"{parentPath}.{showIf.enumFieldName}";

            SerializedProperty enumProperty =
                property.serializedObject.FindProperty(enumPath);

            if (enumProperty == null)
            {
                Debug.LogWarning(
                    $"ShowIf: Could not find enum field '{enumPath}' on {property.serializedObject.targetObject}");
                return true; // Fail safe
            }

            if (enumProperty.propertyType != SerializedPropertyType.Enum)
                return true;

            foreach (int allowedValue in showIf.enumValues)
            {
                if (enumProperty.enumValueIndex == allowedValue)
                    return true;
            }

            return false;
        }
    }
}