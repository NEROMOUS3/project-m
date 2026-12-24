using Source.Code.Core.Attributes;
using UnityEditor;
using UnityEngine;

namespace Source.Code.Core.Editor
{
    [CustomPropertyDrawer(typeof(ReadOnlyFieldAttribute))]
    public class ReadOnlyFieldDrawer: PropertyDrawer
    {
        public override void OnGUI(
            Rect position,
            SerializedProperty property,
            GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            bool previousGUIState = GUI.enabled;
            GUI.enabled = false;

            EditorGUI.PropertyField(
                position,
                property,
                label,
                true
            );

            GUI.enabled = previousGUIState;

            EditorGUI.EndProperty();
        }
        
        public override float GetPropertyHeight(
            SerializedProperty property,
            GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(
                property,
                label,
                true
            );
        }
    }
}
