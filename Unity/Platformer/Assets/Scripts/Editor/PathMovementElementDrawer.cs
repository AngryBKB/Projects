//  using UnityEditor;
//  using UnityEngine;
//
// [CustomPropertyDrawer(typeof(PathMovementElement))]
//  public class PathMovementElementDrawer : PropertyDrawer
//  {
//      public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
//      {
//          //base.OnGUI(position, property, label);
//          //EditorGUILayout.PropertyField(property);
//          var scope = new EditorGUI.PropertyScope(position, label, property);
//          EditorGUI.PropertyField(position, property, label);
//          if (property.isExpanded)
//          {
//              var p = property.FindPropertyRelative("position");
//              //EditorGUILayout.PropertyField(p);
//
//              position.y += 20;
//              EditorGUI.PropertyField(position, p);
//          }
//          
//          scope.Dispose();
//      }
//
//      public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
//      {
//          if (property.isExpanded)
//          {
//              return 80;
//          }
//          
//          return base.GetPropertyHeight(property, label);
//      }
//  }