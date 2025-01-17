using Framework.Core;
using UnityEditor;
using UnityEngine;
using Framework.Netcode;

namespace Framework.Editor
{
    [CustomEditor(typeof(NetworkManager), true)]

    public class NetworkManagerInspector : UnityEditor.Editor
    {
        private SerializedProperty tickRateProp;
        private SerializedProperty ipProp;
        private SerializedProperty portProp;
        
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
            var networkConfigProp = serializedObject.FindProperty("networkConfig");
            tickRateProp = networkConfigProp.FindPropertyRelative("tickRate");
            ipProp = networkConfigProp.FindPropertyRelative("ip");
            portProp = networkConfigProp.FindPropertyRelative("port");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            EditorGUILayout.PropertyField(tickRateProp);
            EditorGUILayout.PropertyField(ipProp);
            EditorGUILayout.PropertyField(portProp);

            if (Application.isPlaying)
            {
                EditorGUILayout.Space();
                
                var networkManager = (NetworkManager) target;
                if (networkManager.isServer || networkManager.isClient)
                {
                    if (GUILayout.Button("Shutdown"))
                    {
                        networkManager.Shutdown();
                    }
                }
                else
                {
                    if (GUILayout.Button("Host"))
                    {
                        networkManager.StartHost();
                    }
                    
                    if (GUILayout.Button("Server"))
                    {
                        networkManager.StartServer();
                    }
                    
                    if (GUILayout.Button("Client"))
                    {
                        networkManager.StartClient();
                    }
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        public override void OnPreviewGUI(Rect r, GUIStyle background)
        {
            if (!EditorApplication.isPlaying)
            {
                return;
            }
            
            var networkManager = target as NetworkManager;
            if (networkManager == null || !networkManager.gameObject.activeInHierarchy)
            {
                return;
            }

            var builder = StringUtility.GetSharedStringBuilder();
            networkManager.ToString(builder);
            GUI.Label(r, builder.ToString(), previewLabelStyle);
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