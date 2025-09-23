using System;
using Framework.Core.Game;
using UnityEditor;

namespace Framework.Editor
{
    [CustomEditor(typeof(ScrollList))]
    public class ScrollListEditor : UnityEditor.Editor
    {
        private SerializedProperty itemPrefabProp;
        private SerializedProperty layoutTypeProp;
        private SerializedProperty horizontalLayoutSettingsProp;
        private SerializedProperty verticalLayoutSettingsProp;
        private SerializedProperty gridLayoutSettingsProp;
        private SerializedProperty gridAxisProp;
        private SerializedProperty gridConstraintProp;
        private SerializedProperty gridConstraintCountProp;
        private SerializedProperty setItemNameWithIndexProp;
        
        private void OnEnable()
        {
            itemPrefabProp = serializedObject.FindProperty("itemPrefab");
            layoutTypeProp = serializedObject.FindProperty("layoutType");
            horizontalLayoutSettingsProp = serializedObject.FindProperty("horizontalLayoutSettings");
            verticalLayoutSettingsProp = serializedObject.FindProperty("verticalLayoutSettings");
            gridLayoutSettingsProp = serializedObject.FindProperty("gridLayoutSettings");
            gridAxisProp = serializedObject.FindProperty("gridAxis");
            gridConstraintProp = serializedObject.FindProperty("gridConstraint");
            gridConstraintCountProp = serializedObject.FindProperty("gridConstraintCount");
            setItemNameWithIndexProp = serializedObject.FindProperty("setItemNameWithIndex");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
        
            EditorGUILayout.PropertyField(itemPrefabProp);
            EditorGUILayout.PropertyField(layoutTypeProp);

            var layoutType = (ScrollList.LayoutType)layoutTypeProp.enumValueIndex;
            switch (layoutType)
            {
                case ScrollList.LayoutType.Horizontal:
                    EditorGUILayout.PropertyField(horizontalLayoutSettingsProp);
                    break;
                case ScrollList.LayoutType.Vertical:
                    EditorGUILayout.PropertyField(verticalLayoutSettingsProp);
                    break;
                case ScrollList.LayoutType.Grid:
                    EditorGUILayout.PropertyField(gridLayoutSettingsProp);
                    EditorGUILayout.PropertyField(gridAxisProp);
                    EditorGUILayout.PropertyField(gridConstraintProp);

                    var gridConstraint = (ScrollList.GridConstraint)gridConstraintProp.enumValueIndex;
                    if (gridConstraint == ScrollList.GridConstraint.FixedColumnCount || gridConstraint == ScrollList.GridConstraint.FixedRowCount)
                    {
                        EditorGUILayout.PropertyField(gridConstraintCountProp);
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            
            EditorGUILayout.PropertyField(setItemNameWithIndexProp);
        
            serializedObject.ApplyModifiedProperties();
        }
    }
}