using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomPropertyDrawer(typeof(MaxTextureSizeAttribute))]
    public class MaxTextureSizeDrawer : PropertyDrawer
    {
        private static readonly int[] sizes = { 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192, 16384 };
        private static readonly GUIContent[] labels = CreateLabels();

        private static GUIContent[] CreateLabels()
        {
            var contents = new GUIContent[sizes.Length];
            for (var i = 0; i < sizes.Length; i++)
            {
                contents[i] = new GUIContent(sizes[i].ToString());
            }

            return contents;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Integer)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            EditorGUI.IntPopup(position, property, labels, sizes, label);
        }
    }
}
