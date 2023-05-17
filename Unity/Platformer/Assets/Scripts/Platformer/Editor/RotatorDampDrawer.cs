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
            
            return 12 * (EditorGUIUtility.singleLineHeight + 2) + 2;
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
                pitch = property.FindPropertyRelative("pitch.current");
                EditorGUI.PropertyField(position, pitch, new GUIContent("Pitch Current"));
                
                position.y += position.height + 2;
                pitch = property.FindPropertyRelative("pitch.target");
                EditorGUI.PropertyField(position, pitch, new GUIContent("Pitch Target"));
                
                position.y += (position.height + 2) * 2;
                var yaw = property.FindPropertyRelative("yaw.time");
                EditorGUI.PropertyField(position, yaw, new GUIContent("Yaw Damp Time"));
                
                position.y += position.height + 2;
                yaw = property.FindPropertyRelative("yaw.current");
                EditorGUI.PropertyField(position, yaw, new GUIContent("Yaw Current"));
                
                position.y += position.height + 2;
                yaw = property.FindPropertyRelative("yaw.target");
                EditorGUI.PropertyField(position, yaw, new GUIContent("Yaw Target"));
                
                position.y += (position.height + 2) * 2;
                var roll = property.FindPropertyRelative("roll.time");
                EditorGUI.PropertyField(position, roll, new GUIContent("Roll Damp Time"));
                
                position.y += position.height + 2;
                roll = property.FindPropertyRelative("roll.current");
                EditorGUI.PropertyField(position, roll, new GUIContent("Roll Current"));
                
                position.y += position.height + 2;
                roll = property.FindPropertyRelative("roll.target");
                EditorGUI.PropertyField(position, roll, new GUIContent("Roll Target"));

                EditorGUI.indentLevel -= 1;
            }

            EditorGUI.EndProperty();
        }
    }
}