using UnityEditor;
using UnityEngine;

namespace Examples.Editor.Ability
{
    [CustomPropertyDrawer(typeof(GenericTeamId))]
    public class GenericTeamIdDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var prop = property.FindPropertyRelative("teamId");
            EditorGUI.PropertyField(position, prop, label);
        }
    }
}