using UnityEditor;
using UnityEngine;

namespace Platformer.Editor
{
    [CustomPropertyDrawer(typeof(RotatorDamp))]
    public class RotatorDampDrawer : PropertyDrawer
    {
        private bool foldout;
        
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!foldout)
            {
                return EditorGUIUtility.singleLineHeight;
            }
            
            return 4 * (EditorGUIUtility.singleLineHeight + 2);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            position.height = EditorGUIUtility.singleLineHeight;
            foldout = EditorGUI.Foldout(position, foldout, "Rotator Damp");
            if (foldout)
            {
                EditorGUI.indentLevel += 1;
                position.y += position.height + 2;
                var pitch = property.FindPropertyRelative("pitch.time");
                EditorGUI.PropertyField(position, pitch, new GUIContent("Pitch Damp Time"));
                
                position.y += position.height + 2;
                var yaw = property.FindPropertyRelative("yaw.time");
                EditorGUI.PropertyField(position, yaw, new GUIContent("Yaw Damp Time"));
                
                position.y += position.height + 2;
                var roll = property.FindPropertyRelative("roll.time");
                EditorGUI.PropertyField(position, roll, new GUIContent("Roll Damp Time"));

                EditorGUI.indentLevel -= 1;
            }

            EditorGUI.EndProperty();
        }
    }
}