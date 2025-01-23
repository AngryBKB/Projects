using UnityEditor;
using UnityEngine;

namespace Framework.Netcode.Editor
{
    [CustomEditor(typeof(NetworkObject))]
    public class NetworkObjectInspector : UnityEditor.Editor
    {
        private SerializedProperty globalObjectIdHashProp;
        private SerializedProperty inScenePlacedSourceGlobalObjectIdHash;
        private SerializedProperty synchronizeTransformProp;

        private void OnEnable()
        {
            globalObjectIdHashProp = serializedObject.FindProperty("globalObjectIdHash");
            inScenePlacedSourceGlobalObjectIdHash = serializedObject.FindProperty("inScenePlacedSourceGlobalObjectIdHash");
            synchronizeTransformProp = serializedObject.FindProperty("synchronizeTransform");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(synchronizeTransformProp);
            
            var guiEnabled = GUI.enabled;
            GUI.enabled = false;
            EditorGUILayout.PropertyField(globalObjectIdHashProp);
            EditorGUILayout.PropertyField(inScenePlacedSourceGlobalObjectIdHash);
            GUI.enabled = guiEnabled;
            
            serializedObject.ApplyModifiedProperties();
        }
    }
}