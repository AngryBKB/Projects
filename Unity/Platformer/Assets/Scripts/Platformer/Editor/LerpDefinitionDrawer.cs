using UnityEditor;
using UnityEngine;

namespace Platformer.Editor
{
    [CustomPropertyDrawer(typeof(LerpDefinition))]
    public class LerpDefinitionDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var count = 1;
            
            var method = property.FindPropertyRelative("method");
            if (method.enumValueIndex != (int) LerpMethod.Cut)
            {
                count += 1;
                if (method.enumValueIndex == (int)LerpMethod.Custom)
                {
                    count += 1;
                }
            }

            return EditorGUIUtility.singleLineHeight * count + 2;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            position.height = EditorGUIUtility.singleLineHeight;
            var method = property.FindPropertyRelative("method");
            EditorGUI.PropertyField(position, method);

            if (method.enumValueIndex != (int) LerpMethod.Cut)
            {
                position.y += position.height + 2;
                EditorGUI.PropertyField(position, property.FindPropertyRelative("duration"));
                
                if (method.enumValueIndex == (int)LerpMethod.Custom)
                {
                    position.y += position.height + 2;
                    EditorGUI.PropertyField(position, property.FindPropertyRelative("curve"));
                }
            }
        }
    }
}