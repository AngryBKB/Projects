using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using Framework.Logger;
using UnityEngine;
using Framework.Hash;
using Framework.Serialization;
using Cache = Framework.Pool.Cache;

namespace Framework.Network
{
    public abstract class NetworkDiscoveryBase<TRequest, TResponse> : MonoBehaviour where TRequest : unmanaged, INetworkDiscoveryRequest where TResponse : unmanaged, INetworkDiscoveryResponse
    {
        [SerializeField]
        private int broadcastPort = 42222;

        [SerializeField]
        private int broadcastKey = 2222;

        [SerializeField]
        private int broadcastVersion = 1;

        [SerializeField, Min(1)]
        private int broadcastInterval = 1;

        protected uint serverId;
        private UdpClient serverUdpClient;
        private UdpClient clientUdpClient;
        private Coroutine broadcastCoroutine;
        
        public void StartServer()
        {
            if (serverUdpClient != null)
            {
                throw new InvalidOperationException("Server already started");
            }

            serverId = XXHash.ToUint32(BitConverter.GetBytes(DateTime.Now.Ticks));
            serverUdpClient = new UdpClient(broadcastPort);
            serverUdpClient.EnableBroadcast = true;
            serverUdpClient.MulticastLoopback = false;
            
            _ = ListenForRequest();
        }
        
        private async Task ListenForRequest()
        {
            while (true)
            {
                try
                {
                    await ReceiveRequestAsync();
                }
                catch (Exception e)
                {
                    Log.ErrorFormat("Error while listening for request: {0}", e.Message);
                    if (serverUdpClient == null)
                    {
                        break;
                    }
                }
            }
        }
        
        private async Task ReceiveRequestAsync()
        {
            var receiveResult = await serverUdpClient.ReceiveAsync();
            var remoteEndPoint = receiveResult.RemoteEndPoint;
            Log.DebugFormat("Received request from {0}:{1}", remoteEndPoint.Address, remoteEndPoint.Port);
            
            using var reader = new BufferReader(receiveResult.Buffer);
            
            reader.Read(out int key);
            if (key != broadcastKey)
            {
                return;
            }

            reader.Read(out int version);
            if (version != broadcastVersion)
            {
                return;
            }

            reader.Read(out TRequest request);
            var response = ProcessRequest(remoteEndPoint, request);
            
            using var writer = new BufferWriter(1024);
            writer.Write(broadcastKey);
            writer.Write(broadcastVersion);
            writer.Write(response);

            Cache.ToArray(writer, out var bytes);
            await serverUdpClient.SendAsync(bytes, writer.length, remoteEndPoint);
        }

        protected abstract TResponse ProcessRequest(IPEndPoint remoteEndPoint, in TRequest request);
        
        public void StartDiscovery(float maxTime = 0)
        {
            if (clientUdpClient != null)
            {
                throw new InvalidOperationException("Client already started");
            }
            
            clientUdpClient = new UdpClient(0);
            clientUdpClient.EnableBroadcast = true;
            clientUdpClient.MulticastLoopback = false;
            
            _ = ListenForResponse();
            broadcastCoroutine = StartCoroutine(BroadcastRequest(maxTime));
        }

        private IEnumerator BroadcastRequest(float maxTime)
        {
            var time = 0f;
            var waitTime = new WaitForSeconds(broadcastInterval);
            while (maxTime <= 0 || time < maxTime)
            {
                try
                {
                    var broadcastEndPoint = new IPEndPoint(IPAddress.Broadcast, broadcastPort);
                
                    using var writer = new BufferWriter(1024);
                    writer.Write(broadcastKey);
                    writer.Write(broadcastVersion);
                    writer.Write(GetRequest());
                
                    Cache.ToArray(writer, out var bytes);
                    clientUdpClient.SendAsync(bytes, writer.length, broadcastEndPoint);
                    Log.Debug("Broadcast request sent.");
                }
                catch (Exception e)
                {
                    Log.ErrorFormat("Error while broadcast request: {0}", e);
                }

                yield return waitTime;
                time += broadcastInterval;
            }

            broadcastCoroutine = null;
        }

        protected abstract TRequest GetRequest();
        
        private async Task ListenForResponse()
        {
            while (true)
            {
                try
                {
                    await ReceiveResponseAsync();
                }
                catch (Exception e)
                {
                    Log.ErrorFormat("Error while listening for UDP response: {0}", e);
                    if (clientUdpClient == null)
                    {
                        break;
                    }
                }
            }
        }

        private async Task ReceiveResponseAsync()
        {
            var receiveResult = await clientUdpClient.ReceiveAsync();
            var remoteEndPoint = receiveResult.RemoteEndPoint;
            Log.DebugFormat("Received response from {0}:{1}", remoteEndPoint.Address, remoteEndPoint.Port);

            var reader = new BufferReader(receiveResult.Buffer);
            reader.Read(out int key);
            if (key != broadcastKey)
            {
                return;
            }

            reader.Read(out int version);
            if (version != broadcastVersion)
            {
                return;
            }
            
            reader.Read(out TResponse response);
            ProcessResponse(remoteEndPoint, response);
        }
        
        protected abstract void ProcessResponse(IPEndPoint remoteEndPoint, in TResponse response);
        
        public void Shutdown()
        {
            if (serverUdpClient != null)
            {
                try
                {
                    serverUdpClient.Close();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
                
                serverUdpClient = null;
            }
            
            if (clientUdpClient != null)
            {
                try
                {
                    clientUdpClient.Close();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
                
                clientUdpClient = null;
            }

            if (broadcastCoroutine != null)
            {
                StopCoroutine(broadcastCoroutine);
                broadcastCoroutine = null;
            }
            
            CancelInvoke();
        }

        protected virtual void OnDestroy()
        {
            Shutdown();
        }
    }
}