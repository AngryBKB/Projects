using UnityEditor;
using UnityEngine;

namespace Examples.Editor
{
    [CustomPropertyDrawer(typeof(LFloat))]
    public class LFloatDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var prop = property.FindPropertyRelative("value");
            EditorGUI.BeginChangeCheck();
            var value = EditorGUI.FloatField(position, property.displayName, prop.intValue * LFloat.PrecisionFactor);
            if (EditorGUI.EndChangeCheck())
            {
                prop.intValue = (int)(value * LFloat.Precision);
                prop.serializedObject.ApplyModifiedProperties();
            }
        }
    }
}