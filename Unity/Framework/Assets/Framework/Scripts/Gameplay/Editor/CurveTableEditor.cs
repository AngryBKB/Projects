using UnityEditor;
using UnityEditorInternal;

namespace Framework.Gameplay.Editor
{
    [CustomEditor(typeof(CurveTable))]
    public class CurveTableEditor : UnityEditor.Editor
    {
        private ReorderableList reorderableLists;

        private void OnEnable()
        {
            var elements = serializedObject.FindProperty("items");
            reorderableLists = new ReorderableList(serializedObject, elements, true, false, true, true);
            reorderableLists.drawElementCallback += (rect, index, isActive, isFocused) =>
            {
                EditorGUI.indentLevel += 1;
                var element = elements.GetArrayElementAtIndex(index);
                EditorGUI.PropertyField(rect, element, true);
                EditorGUI.indentLevel -= 1;
            };

            reorderableLists.elementHeightCallback += index =>
            {
                var element = elements.GetArrayElementAtIndex(index);
                return EditorGUI.GetPropertyHeight(element, true);
            };
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            reorderableLists.DoLayoutList();

            serializedObject.ApplyModifiedProperties();
        }
    }
}