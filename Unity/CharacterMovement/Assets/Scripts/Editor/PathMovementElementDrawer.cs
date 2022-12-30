// using UnityEditor;
// using UnityEngine;

//[CustomPropertyDrawer(typeof(PathMovementElement))]
// public class PathMovementElementDrawer : PropertyDrawer
// {
//     public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//     {
//         //base.OnGUI(position, property, label);
//         //EditorGUILayout.PropertyField(property);
//         EditorGUI.BeginProperty(position, label, property);
//         if (property.isExpanded)
//         {
//             var p = property.FindPropertyRelative("position");
//             EditorGUILayout.PropertyField(p);
//         }
//         else
//         {
//             EditorGUI.PropertyField(position, property, label);
//         }
//         
//         EditorGUI.EndProperty();
//     }
// }