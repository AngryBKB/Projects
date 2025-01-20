using UnityEditor;
using UnityEngine;

namespace Framework.Netcode.Editor
{
    [CustomEditor(typeof(NetworkObject))]
    public class NetworkObjectInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            var networkObject = (NetworkObject)target;

            var guiEnabled = GUI.enabled;
            GUI.enabled = false;
            EditorGUILayout.TextField(nameof(NetworkObject.globalObjectIdHash), networkObject.globalObjectIdHash.ToString());
            GUI.enabled = guiEnabled;
            
            serializedObject.ApplyModifiedProperties();
        }
    }
}