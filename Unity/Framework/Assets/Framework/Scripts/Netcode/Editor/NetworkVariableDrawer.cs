using UnityEditor;
using UnityEngine;

namespace Framework.Netcode.Editor
{
    [CustomPropertyDrawer(typeof(NetworkVariable<>))]
    public class NetworkVariableDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var currentValueProperty = property.FindPropertyRelative("currentValue");
            if (currentValueProperty == null)
            {
                EditorGUI.LabelField(position, label, new GUIContent("Type not renderable"));
            }
            else
            {
                EditorGUI.PropertyField(position, currentValueProperty, label, true);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var currentValueProperty = property.FindPropertyRelative("currentValue");
            if (currentValueProperty != null)
            {
                return EditorGUI.GetPropertyHeight(currentValueProperty);
            }

            return base.GetPropertyHeight(property, label);
        }
    }
}