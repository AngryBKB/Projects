using System.Text;
using UnityEngine;

namespace Framework.Netcode
{
    [RequireComponent(typeof(NetworkManager))]
    public class NetworkManagerHUD : MonoBehaviour
    {
        [SerializeField]
        private float offsetX;
        
        [SerializeField]
        private float offsetY;
        
        private NetworkManager networkManager;

        private readonly StringBuilder stringBuilder = new StringBuilder(1024);
        private GUIStyle buttonStyle;
        private GUIStyle labelStyle;
        
        private void Awake()
        {
            networkManager = GetComponent<NetworkManager>();
        }

        private void OnGUI()
        {
            if (buttonStyle == null)
            {
                buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 24 };
            }

            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label) { fontSize = 24 };
            }
            
            GUILayout.BeginArea(new Rect(10 + offsetX, 40 + offsetY, 300, 540));

            if (!networkManager.isServer && !networkManager.isClient)
            {
                StartButtons();
            }
            else
            {
                StatusLabels();
            }
            
            GUILayout.EndArea();
        }

        private void StartButtons()
        {
            if (GUILayout.Button("Host", buttonStyle))
            {
                networkManager.StartHost();
            }

            if (GUILayout.Button("Client", buttonStyle))
            {
                networkManager.StartClient();
            }

            if (GUILayout.Button("Server", buttonStyle))
            {
                networkManager.StartServer();
            }
        }

        private void StatusLabels()
        {
            if (GUILayout.Button("Shutdown", buttonStyle))
            {
                networkManager.Shutdown();
            }

#if UNITY_EDITOR || NETCODE_DEBUG
            stringBuilder.Clear();
            NetworkDebug.ToString(stringBuilder);
            GUILayout.Label(stringBuilder.ToString(), labelStyle);
#endif
        }
    }
}