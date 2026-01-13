using System.Net;
using Framework.Network;
using UnityEngine;

namespace Examples.Lockstep
{
    public class NetworkDiscoveryLockstep : NetworkDiscoveryBase<NetworkDiscoveryRequest, NetworkDiscoveryResponseLockstep>
    {
        public static NetworkDiscoveryLockstep instance;
        
        [SerializeField, Space]
        public FindServerEvent<NetworkDiscoveryResponseLockstep> findServerEvent = new FindServerEvent<NetworkDiscoveryResponseLockstep>();

        private void Awake()
        {
            instance = this;
        }

        public static void SetupInstance()
        {
            if (instance == null)
            {
                var go = new GameObject(nameof(NetworkDiscoveryLockstep));
                go.AddComponent<NetworkDiscoveryLockstep>();
            }
        }

        protected override NetworkDiscoveryResponseLockstep ProcessRequest(IPEndPoint remoteEndPoint, in NetworkDiscoveryRequest request)
        {
            var response = new NetworkDiscoveryResponseLockstep();
            response.serverId = serverId;
            LockstepServer.Instance.GetRoomLocalSimpleData(ref response.data);
            
            return response;
        }

        protected override NetworkDiscoveryRequest GetRequest()
        {
            return new NetworkDiscoveryRequest();
        }

        protected override void ProcessResponse(IPEndPoint remoteEndPoint, in NetworkDiscoveryResponseLockstep response)
        {
            findServerEvent.Invoke(remoteEndPoint, response);
        }

        public static void TryShutdown()
        {
            if (instance != null)
            {
                instance.findServerEvent = null;
                instance.Shutdown();
            }
        }

        protected override void OnDestroy()
        {
            instance = null;
            base.OnDestroy();
        }
    }

    public struct NetworkDiscoveryResponseLockstep : INetworkDiscoveryResponse
    {
        public uint serverId;
        public RoomLocalSimpleData data;
    }
}