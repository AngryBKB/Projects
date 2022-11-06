using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(AssetGroup), true)]
    public class AssetGroupInspector : UnityEditor.Editor
    {
        private SerializedProperty packModeProp;
        private SerializedProperty bundleNamingModeProp;
        private SerializedProperty bundleNamingRemoveRootEntryPathProp;
        private SerializedProperty replaceExtensionSeparatorCharWithProp;
        private SerializedProperty entriesProp;



        private void OnEnable()
        {
            packModeProp = serializedObject.FindProperty("packMode");
            bundleNamingModeProp = serializedObject.FindProperty("bundleNamingMode");
            bundleNamingRemoveRootEntryPathProp = serializedObject.FindProperty("bundleNamingRemoveRootEntryPath");
            replaceExtensionSeparatorCharWithProp = serializedObject.FindProperty("replaceExtensionSeparatorCharWith");
            entriesProp = serializedObject.FindProperty("entries");

        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(packModeProp);
            GUI.enabled = packModeProp.enumValueIndex != (int)AssetPackMode.Editor;
            EditorGUILayout.PropertyField(bundleNamingModeProp);
            EditorGUILayout.PropertyField(bundleNamingRemoveRootEntryPathProp);
            EditorGUILayout.PropertyField(replaceExtensionSeparatorCharWithProp);

            GUI.enabled = true;
            EditorGUILayout.PropertyField(entriesProp);

            serializedObject.ApplyModifiedProperties();
        }
    }
}