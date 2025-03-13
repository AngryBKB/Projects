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
            
            DrawLabel(ref rect, new GUIContent("Network Config"), EditorStyles.boldLabel);
            DrawProperty(ref rect, property.FindPropertyRelative("tickRate"));
            DrawProperty(ref rect, property.FindPropertyRelative("maxPlayer"));
            DrawProperty(ref rect, property.FindPropertyRelative("authenticator"));

            AddSpace(ref rect);
            DrawLabel(ref rect, new GUIContent("Network Server"), EditorStyles.boldLabel);
            DrawProperty(ref rect, property.FindPropertyRelative("ip"));
            DrawProperty(ref rect, property.FindPropertyRelative("port"));

            AddSpace(ref rect);
            DrawLabel(ref rect, new GUIContent("Player Prefab"), EditorStyles.boldLabel);
            DrawProperty(ref rect, property.FindPropertyRelative("autoCreatePlayer"));
            DrawProperty(ref rect, property.FindPropertyRelative("playerPrefab"));
            
            AddSpace(ref rect);
            DrawLabel(ref rect, new GUIContent("Network Prefabs"), EditorStyles.boldLabel);
            DrawProperty(ref rect, property.FindPropertyRelative("prefabs"));
            DrawProperty(ref rect, property.FindPropertyRelative("prefabsLists"));
        }

        private void DrawProperty(ref Rect rect, SerializedProperty property)
        {
            EditorGUI.PropertyField(rect, property);
            var h = EditorGUI.GetPropertyHeight(property);

            AddHeight(ref rect, h);
        }
        
        private void DrawLabel(ref Rect rect, GUIContent content)
        {
            DrawLabel(ref rect, content, EditorStyles.label);
        }

        private void DrawLabel(ref Rect rect, GUIContent content, GUIStyle style)
        {
            EditorGUI.LabelField(rect, content, style);
            AddHeight(ref rect, 18);

        }

        private void AddSpace(ref Rect rect)
        {
            AddHeight(ref rect, 10);
        }
        
        private void AddHeight(ref Rect rect, float h)
        {
            rect.y += h;
            height += h;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return height;
        }
    }
}