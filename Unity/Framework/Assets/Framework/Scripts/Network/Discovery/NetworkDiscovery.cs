using System;
using System.Net;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.Netcode
{
    [Serializable]
    public class FindServerEvent<T> : UnityEvent<IPEndPoint, T> where T : INetworkDiscoveryResponse
    {
        
    }

    public class NetworkDiscovery : NetworkDiscoveryBase<NetworkDiscoveryRequest, NetworkDiscoveryResponse>
    {
        [SerializeField]
        private FindServerEvent<NetworkDiscoveryResponse> findServerEvent = new FindServerEvent<NetworkDiscoveryResponse>();

        public FindServerEvent<NetworkDiscoveryResponse> onFindServer
        {
            get
            {
                return findServerEvent;
            }
            set
            {
                findServerEvent = value;
            }
        }
        
        protected override NetworkDiscoveryResponse ProcessRequest(IPEndPoint remoteEndPoint, in NetworkDiscoveryRequest request)
        {
            var response = new NetworkDiscoveryResponse();
            response.serverId = serverId;

            return response;
        }
        
        protected sealed override NetworkDiscoveryRequest GetRequest()
        {
            return new NetworkDiscoveryRequest();
        }

        protected override void ProcessResponse(IPEndPoint remoteEndPoint, in NetworkDiscoveryResponse response)
        {
            findServerEvent.Invoke(remoteEndPoint, response);
        }
    }
}