using System.Collections.Generic;
using UnityEditor;
using UnityEditorInternal;

namespace Framework.GameplayAbilities.Editor
{
    [CustomEditor(typeof(CurveTable))]
    public class CurveTableEditor : UnityEditor.Editor
    {
        private CurveTable curveTable;

        private ReorderableList reorderableLists;

        private void OnEnable()
        {
            curveTable = (CurveTable) target;

            var elements = serializedObject.FindProperty("items");
            reorderableLists = new ReorderableList(serializedObject, elements, true, false, true, true);
            reorderableLists.drawElementCallback += (rect, index, active, focused) =>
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