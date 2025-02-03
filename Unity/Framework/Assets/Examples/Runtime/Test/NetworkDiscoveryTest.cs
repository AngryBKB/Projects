using System.Net;
using Framework.Logger;
using Framework.Network;
using UnityEngine;

namespace Examples
{
    public class NetworkDiscoveryTest : MonoBehaviour
    {
        private NetworkDiscovery networkDiscovery;
        
        private void Start()
        {
            networkDiscovery = GetComponent<NetworkDiscovery>();
            networkDiscovery.onFindServer.AddListener(OnFindServer);
        }

        private static void OnFindServer(IPEndPoint point, NetworkDiscoveryResponse response)
        {
            Log.DebugFormat("OnFindServer:{0}, {1}", point, response);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.A))
            {
                networkDiscovery.StartServer();
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                networkDiscovery.StartDiscovery();
            }

            if (Input.GetKeyDown(KeyCode.D))
            {
                networkDiscovery.Shutdown();
            }
        }
    }
}