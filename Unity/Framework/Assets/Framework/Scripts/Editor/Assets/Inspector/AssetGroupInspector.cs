using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(AssetGroup), true)]
    public class AssetGroupInspector : UnityEditor.Editor
    {
        private SerializedProperty packModeProp;
        private SerializedProperty replaceExtensionSeparatorCharWithProp;
        private SerializedProperty filterProp;
        private SerializedProperty entriesProp;

        private void OnEnable()
        {
            packModeProp = serializedObject.FindProperty("packMethod");
            replaceExtensionSeparatorCharWithProp = serializedObject.FindProperty("replaceExtensionSeparatorCharWith");
            filterProp = serializedObject.FindProperty("filter");
            entriesProp = serializedObject.FindProperty("entries");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(packModeProp);
            GUI.enabled = packModeProp.enumValueIndex != (int)AssetPackMethod.Editor;
            EditorGUILayout.PropertyField(replaceExtensionSeparatorCharWithProp);
            EditorGUILayout.PropertyField(filterProp);

            GUI.enabled = true;
            EditorGUILayout.PropertyField(entriesProp);

            serializedObject.ApplyModifiedProperties();
        }
    }
}