using Framework.Property;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomPropertyDrawer(typeof(IndentAttribute))]
    public class IndentDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var indentAttribute = (IndentAttribute)attribute;

            EditorGUI.indentLevel += indentAttribute.level;
            
            EditorGUI.PropertyField(position, property, label);
            
            EditorGUI.indentLevel -= indentAttribute.level;
        }
    }
}