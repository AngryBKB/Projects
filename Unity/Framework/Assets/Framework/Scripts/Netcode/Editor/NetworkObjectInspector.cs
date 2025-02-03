using System.Text;
using UnityEditor;
using UnityEngine;

namespace Framework.Netcode.Editor
{
    [CustomEditor(typeof(NetworkObject))]
    public class NetworkObjectInspector : UnityEditor.Editor
    {
        private SerializedProperty serverOnlyProp;
        private SerializedProperty globalObjectIdHashProp;
        private SerializedProperty inScenePlacedSourceGlobalObjectIdHash;
        private SerializedProperty synchronizeTransformProp;
        private readonly StringBuilder stringBuilder = new StringBuilder(1024);

        private GUIStyle m_PreviewLabelStyle;
        protected GUIStyle previewLabelStyle
        {
            get
            {
                if (m_PreviewLabelStyle == null)
                {
                    m_PreviewLabelStyle = new GUIStyle("PreOverlayLabel")
                    {
                        richText = true,
                        alignment = TextAnchor.UpperLeft,
                        fontStyle = FontStyle.Normal
                    };
                }

                return m_PreviewLabelStyle;
            }
        }

        private void OnEnable()
        {
            serverOnlyProp = serializedObject.FindProperty("serverOnly");
            globalObjectIdHashProp = serializedObject.FindProperty("assetId");
            inScenePlacedSourceGlobalObjectIdHash = serializedObject.FindProperty("sceneId");
            synchronizeTransformProp = serializedObject.FindProperty("synchronizeTransform");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(serverOnlyProp);

            EditorGUILayout.Space();
            if (!serverOnlyProp.boolValue)
            {
                EditorGUILayout.PropertyField(synchronizeTransformProp);
            }
            
            var guiEnabled = GUI.enabled;
            GUI.enabled = false;
            EditorGUILayout.PropertyField(globalObjectIdHashProp);
            EditorGUILayout.PropertyField(inScenePlacedSourceGlobalObjectIdHash);
            GUI.enabled = guiEnabled;
            
            serializedObject.ApplyModifiedProperties();
        }

        public override void OnPreviewGUI(Rect r, GUIStyle background)
        {
            if (!EditorApplication.isPlaying)
            {
                return;
            }
            
            var networkObject = target as NetworkObject;
            if (networkObject == null)
            {
                return;
            }

            stringBuilder.Clear();
            networkObject.ToString(stringBuilder);
            GUI.Label(r, stringBuilder.ToString(), previewLabelStyle);
        }
        
        public override bool HasPreviewGUI()
        {
            return Application.isPlaying;
        }

        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }
    }
}