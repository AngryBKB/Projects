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
        
        private void Awake()
        {
            networkManager = GetComponent<NetworkManager>();
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10 + offsetX, 40 + offsetY, 200, 10000));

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
            if (GUILayout.Button("Host"))
            {
                networkManager.StartHost();
            }

            if (GUILayout.Button("Client"))
            {
                networkManager.StartClient();
            }

            if (GUILayout.Button("Server"))
            {
                networkManager.StartServer();
            }
        }

        private void StatusLabels()
        {
            if (networkManager.isServer && networkManager.isClient)
            {
                GUILayout.Label("<b>Host</b>: Running");
   
            }
            else if (networkManager.isServer)
            {
                GUILayout.Label("<b>Server</b>: Running");
            }
            else
            {
                var rtt = networkManager.networkClient.rtt;
                var label = string.Format("<b>Client</b>: Running, rtt:{0:F1}ms", rtt * 1000);
                GUILayout.Label(label);
            }
            
            if (GUILayout.Button("Shutdown"))
            {
                networkManager.Shutdown();
            }
        }
    }
}