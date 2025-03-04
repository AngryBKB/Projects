using UnityEditor;
using UnityEngine;

namespace Framework.Netcode.Editor
{
    [CustomPropertyDrawer(typeof(NetworkConfig))]
    public class NetworkConfigDrawer : PropertyDrawer
    {
        private float height;
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            height = 0f;
            
            var rect = position;
            rect.height = 18;

            DrawProperty(ref rect, property.FindPropertyRelative("tickRate"));
            DrawProperty(ref rect, property.FindPropertyRelative("ip"));
            DrawProperty(ref rect, property.FindPropertyRelative("port"));
            DrawProperty(ref rect, property.FindPropertyRelative("autoCreatePlayer"));
            DrawProperty(ref rect, property.FindPropertyRelative("maxPlayer"));
            DrawProperty(ref rect, property.FindPropertyRelative("playerPrefab"));
            DrawProperty(ref rect, property.FindPropertyRelative("prefabs"));
            DrawProperty(ref rect, property.FindPropertyRelative("prefabsLists"));
        }

        private void DrawProperty(ref Rect rect, SerializedProperty property)
        {
            EditorGUI.PropertyField(rect, property);
            var h = EditorGUI.GetPropertyHeight(property);
            rect.y += h;

            height += h;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return height;
        }
    }
}