using System.Net;
using Framework.Logger;
using Framework.Network;
using UnityEngine;
using UnityEngine.InputSystem;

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
            if (ExampleInput.KeyPressed(Key.A))
            {
                networkDiscovery.StartServer();
            }

            if (ExampleInput.KeyPressed(Key.S))
            {
                networkDiscovery.StartDiscovery();
            }

            if (ExampleInput.KeyPressed(Key.D))
            {
                networkDiscovery.Shutdown();
            }
        }
    }
}