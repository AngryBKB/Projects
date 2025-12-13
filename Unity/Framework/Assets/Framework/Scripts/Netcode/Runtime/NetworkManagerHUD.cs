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
            stringBuilder.Clear();

            var time = networkManager.serverTime.time;
            if (networkManager.isServer)
            {
                if (networkManager.isClient)
                {
                    stringBuilder.AppendFormat("<b>Host</b>: Running, time:{0:F}s", time);
                }
                else
                {
                    stringBuilder.AppendFormat("<b>Server</b>: Running, time:{0:F}s", time);
                }
            }
            else
            {
                var rtt = networkManager.networkClient.rtt;
                stringBuilder.AppendFormat("<b>Client</b>: Running, time:{0:F}s, rtt:{1:F1}ms", time, rtt * 1000);
            }
            
            GUILayout.Label(stringBuilder.ToString(), labelStyle);

            if (GUILayout.Button("Shutdown", buttonStyle))
            {
                networkManager.Shutdown();
            }
        }
    }
}