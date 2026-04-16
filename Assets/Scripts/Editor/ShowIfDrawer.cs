using TNova.Core.Attributes;
using UnityEditor;
using UnityEngine;

namespace TNova.Editor
{
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;
            bool conditionMet = IsConditionMet(property, showIf);

            if (!conditionMet)
                return;

            bool previousState = GUI.enabled;
            GUI.enabled = conditionMet;

            EditorGUI.PropertyField(position, property, label, true);

            GUI.enabled = previousState;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            ShowIfAttribute showIf = (ShowIfAttribute)attribute;
            bool conditionMet = IsConditionMet(property, showIf);

            if (!conditionMet)
                return 0f;

            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        private bool IsConditionMet(SerializedProperty property, ShowIfAttribute showIf)
        {
            string propertyPath = property.propertyPath;
            int lastDot = propertyPath.LastIndexOf('.');
            string parentPath = lastDot >= 0 ? propertyPath.Substring(0, lastDot) : "";

            string targetPath = string.IsNullOrEmpty(parentPath)
                ? showIf.fieldName
                : $"{parentPath}.{showIf.fieldName}";

            SerializedProperty targetProperty =
                property.serializedObject.FindProperty(targetPath);

            if (targetProperty == null)
            {
                Debug.LogWarning($"ShowIf: Could not find field '{targetPath}'");
                return true; // fail-safe
            }

            foreach (object value in showIf.compareValues)
            {
                if (PropertyEquals(targetProperty, value))
                    return true;
            }

            return false;
        }

        private bool PropertyEquals(SerializedProperty prop, object value)
        {
            switch (prop.propertyType)
            {
                case SerializedPropertyType.Boolean:
                    return value is bool b && prop.boolValue == b;

                case SerializedPropertyType.Integer:
                    return value is int i && prop.intValue == i;

                case SerializedPropertyType.Float:
                    return value is float f && Mathf.Approximately(prop.floatValue, f);

                case SerializedPropertyType.String:
                    return value is string s && prop.stringValue == s;

                case SerializedPropertyType.Enum:
                    return value != null &&
                           prop.enumValueIndex == (int)value;

                case SerializedPropertyType.ObjectReference:
                    return value is Object o && prop.objectReferenceValue == o;

                default:
                    Debug.LogWarning($"ShowIf: Unsupported type {prop.propertyType}");
                    return false;
            }
        }
    }
}