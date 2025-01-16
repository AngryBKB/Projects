using System;
using System.Collections.Generic;
using System.Net;
using Framework.Core.Game;
using Framework.ECS;
using Framework.Logger;
using Framework.Network;
using Framework.Pool;

namespace Examples
{
    public class NetworkConnectionManager
    {
        private NetworkManager networkManager;
        private NetworkImpl networkImpl;
        internal readonly NetworkClient localClient = new NetworkClient();
        public string disconnectReason { get; internal set; }
        public bool isListening { get; internal set; }

        public ConnectionData connectionData = ConnectionData.defaultConnectionData;
        private readonly Dictionary<int, int> channelIdToClientId = new Dictionary<int, int>();
        private readonly Dictionary<int, int> clientIdToChannelId = new Dictionary<int, int>();
        internal readonly Dictionary<int, NetworkClient> networkClients = new Dictionary<int, NetworkClient>();
        internal readonly List<int> connectedClientIds = new List<int>();
        
        private int clientIdGenerator = 1;
        
        public void Init(NetworkManager networkManager, NetworkProtocol protocol)
        {
            this.networkManager = networkManager;
            disconnectReason = null;

            networkImpl = new NetworkImpl();
            networkImpl.onCreateNewSession += channel => new Session(networkImpl, channel, null);
            networkImpl.onSessionDestroy += ObjectBase.Destroy;
            
            networkImpl.Setup(protocol);
            networkImpl.serializer = new MessageSerializer();
            networkImpl.dispatcher = new MessageDispatcher();
            networkImpl.onSessionAccept += OnSessionAccept;
        }

        public bool StartServer()
        {
            networkImpl.Accept(connectionData.GetIPEndPoint());
            return true;
        }

        public bool StartClient()
        {
            var session = networkImpl.Connect(connectionData.GetIPEndPoint());
            NetworkSessionComponent.Add(session, networkManager);
            
            return true;
        }

        internal void Update()
        {
            networkImpl.Update();
        }

        //server side
        private void OnSessionAccept(Session session)
        {
            NetworkSessionComponent.Add(session, networkManager);
            OnSessionConnect(session);
        }

        //client side
        internal void OnSessionConnect(Session session)
        {
            var channelId = session.channelId;
            if (channelIdToClientId.TryGetValue(channelId, out var clientId))
            {
                throw new Exception($"already connected, {channelId}, {clientId}");
            }

            var sessionHandleComponent = NetworkSessionHandleComponent.Add(session, networkManager);
            
            if (localClient.isServer)
            {
                clientId = clientIdGenerator++;
            }
            else
            {
                clientId = NetworkManager.ServerClientId;
            }

            sessionHandleComponent.clientId = clientId;
            
            clientIdToChannelId[clientId] = channelId;
            channelIdToClientId[channelId] = clientId;

            if (localClient.isClient)
            {
                SendConnectionRequest();
            }
        }
        
        private void SendConnectionRequest()
        {
            var message = new ConnectionRequestMessage();
            message.connectionData = networkManager.networkConfig.connectionData;
            SendMessage(message, NetworkManager.ServerClientId);
        }

        private NetworkClient AddClient(int clientId)
        {
            NetworkClient client;
            if (clientId == NetworkManager.ServerClientId)
            {
                client = localClient;
                client.SetRole(true, true);
            }
            else
            {
                client = new NetworkClient();
                client.SetRole(false, true);
            }
            
            client.clientId = clientId;
            client.isConnected = true;
            networkClients[clientId] = client;

            if (connectedClientIds.Count > 0)
            {
                var message = new ClientConnectedMessage();
                message.clientId = clientId;
                SendMessage(message, connectedClientIds);
            }
            
            connectedClientIds.Add(clientId);

            return client;
        }

        internal void OnSessionDisconnect(int channelId)
        {
            if (!channelIdToClientId.TryGetValue(channelId, out var clientId))
            {
                if (!localClient.isServer)
                {
                    clientId = localClient.clientId;
                }
                else
                {
                    throw new Exception($"no connected client:{channelId}");
                }
                
                channelIdToClientId.Remove(channelId);
                clientIdToChannelId.Remove(clientId);
            }

            if (!localClient.isServer && clientId == NetworkManager.ServerClientId)
            {
                clientId = localClient.clientId;
            }

            if (localClient.isServer)
            {
                OnClientDisconnectFromServer(clientId);
            }
            else
            {
                networkManager.Shutdown();
            }
        }

        //server side
        private void OnClientDisconnectFromServer(int clientId)
        {
            if (!localClient.isServer)
            {
                throw new Exception("[OnClientDisconnectFromServer] Was invoked by non-server instance!");
            }

            if (networkClients.TryGetValue(clientId, out var client))
            {
                connectedClientIds.Remove(clientId);
                if (connectedClientIds.Count > 0)
                {
                    var message = new ClientDisconnectedMessage();
                    message.clientId = clientId;
                    SendMessage(message, connectedClientIds);
                }
                
                networkClients.Remove(clientId);
                connectedClientIds.Remove(clientId);
            }
        }

        //server side
        internal void HandleConnectionRequest(int clientId)
        {
            var client = AddClient(clientId);
            if (clientId != NetworkManager.ServerClientId)
            {
                var message = new ConnectionResponseMessage();
                message.clientId = clientId;
                message.tick = networkManager.tick;
                message.connectedClientIds = connectedClientIds;
                SendMessage(message, clientId);
            }
            // else
            // {
            //     client.isConnected = true;
            // }
        }

        //client side
        internal void HandleConnectionResponse(ConnectionResponseMessage message)
        {
            localClient.clientId = message.clientId;
            localClient.isConnected = true;
            localClient.SetRole(false, true);
            connectedClientIds.AddRange(message.connectedClientIds);
            var networkTime = new NetworkTime(networkManager.networkConfig.tickRate, message.tick);
            networkManager.networkTimeSystem.SyncTime(networkTime.time);
        }

        internal void HandleClientConnectedMessage(ClientConnectedMessage message)
        {
            connectedClientIds.Add(message.clientId);
        }

        internal void HandleClientDisconnectedMessage(ClientDisconnectedMessage message)
        {
            connectedClientIds.Remove(message.clientId);
        }

        public void SendMessage(IMessage message, int clientId)
        {
            // Prevent server sending to itself
            if (localClient.isServer && clientId == NetworkManager.ServerClientId)
            {
                return;
            }

            if (!localClient.isServer && clientId != NetworkManager.ServerClientId)
            {
                throw new ArgumentException($"Clients may only send messages to {nameof(NetworkManager.ServerClientId)}");
            }

            SendMessageInternal(clientId, message);
        }

        public void SendMessage(IMessage message, IReadOnlyList<int> clientIds)
        {
            if (localClient.isServer)
            {
                var temp = ListPool<int>.Get();
                foreach (var clientId in clientIds)
                {
                    if (clientId == NetworkManager.ServerClientId)
                    {
                        continue;
                    }
                    
                    temp.Add(clientId);
                }
                
                SendMessageInternal(message, temp);
                ListPool<int>.Release(temp);
                return;
            }
            
            if (clientIds.Count != 1 || clientIds[0] != NetworkManager.ServerClientId)
            {
                throw new ArgumentException($"Clients may only send messages to {nameof(NetworkManager.ServerClientId)}");
            }

            SendMessageInternal(message, clientIds);
        }

        private void SendMessageInternal(IMessage message, IReadOnlyList<int> clientIds)
        {
            foreach (var clientId in clientIds)
            {
                SendMessageInternal(clientId, message);
            }
        }
        
        private void SendMessageInternal(int clientId, IMessage message)
        {
            if (clientIdToChannelId.TryGetValue(clientId, out var channelId))
            {
                networkImpl.Send(channelId, message);
            }
            else
            {
                Log.Error("not exist channel for client:{0}", clientId);
            }
        }
        
        internal void DisconnectClient(int clientId, string reason = null)
        {
            if (!localClient.isServer)
            {
                throw new Exception($"Only server can disconnect remote clients. Please use `{nameof(Shutdown)}()` instead.");
            }
            
            if (clientId == NetworkManager.ServerClientId)
            {
                Log.Warning("Disconnecting the local server-host client is not allowed. Use NetworkManager.Shutdown instead.");
                return;
            }
            
            if (!string.IsNullOrEmpty(reason))
            {
                var message = new DisconnectReasonMessage
                {
                    reason = reason
                };
                
                SendMessage(message, clientId);
            }

            DisconnectRemoteClient(clientId);
        }

        private void DisconnectRemoteClient(int clientId)
        {
            if (clientIdToChannelId.TryGetValue(clientId, out var channelId))
            {
                networkImpl.CloseChannel(channelId);
            }
        }
        
        public IReadOnlyList<int> GetConnectedClientIds()
        {
            return connectedClientIds;
        }

        public void Shutdown()
        {
            if (networkImpl != null)
            {
                networkImpl.Close();
                networkImpl = null;
            }

            connectionData = ConnectionData.defaultConnectionData;
            connectedClientIds.Clear();
            channelIdToClientId.Clear();
            clientIdToChannelId.Clear();
            networkClients.Clear();
            localClient.Clear();
            isListening = false;
            networkManager = null;
        }
        
#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder stringBuilder)
        {
            stringBuilder.AppendFormat("{0}:\n", nameof(NetworkConnectionManager));
            stringBuilder.AppendFormat("{0}:{1}\n", nameof(localClient), localClient);
            stringBuilder.AppendFormat("{0}:\n", nameof(networkClients));
            foreach (var networkClient in networkClients.Values)
            {
                stringBuilder.AppendLine(networkClient.ToString());
            }
            
            stringBuilder.AppendFormat("\n{0}:\n", nameof(connectedClientIds));
            foreach (var clientId in connectedClientIds)
            {
                stringBuilder.AppendFormat("{0},", clientId);
            }

            stringBuilder.Append("\n");
        }
#endif
    }

    public readonly struct ConnectionData
    {
        public readonly IPAddress ip;
        public readonly int port;
        
        public static ConnectionData defaultConnectionData = new ConnectionData(IPAddress.Parse("127.0.0.1"), 44444);

        public ConnectionData(IPAddress ip, int port)
        {
            this.ip = ip;
            this.port = port;
        }

        public IPEndPoint GetIPEndPoint()
        {
            return new IPEndPoint(ip, port);
        }
    }
}