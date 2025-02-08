using System;
using System.Collections.Generic;
using Framework.Logger;
using Object = UnityEngine.Object;

namespace Framework.Netcode
{
    public class NetworkServer
    {
        internal NetworkManager networkManager;
        private NetworkSpawnManager spawnManager;
        public NetworkConnectionToClient localConnection { get; internal set; }
        private readonly Dictionary<int, NetworkConnectionToClient> networkConnections = new Dictionary<int, NetworkConnectionToClient>();
        private static readonly List<NetworkConnectionToClient> networkConnectionCopy = new List<NetworkConnectionToClient>(128);

        internal bool isListening { get; private set; }
        public bool isLoadingScene { get; private set; }
        public bool isClientListening
        {
            get { return localConnection != null; }
        }
        
        internal void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            spawnManager = networkManager.spawnManager;
            RegisterConnectionEvent();
        }

        internal void Listen()
        {
            try
            {
                networkManager.connectionManager.StartServer();
                isListening = true;
            }
            catch (Exception e)
            {
                Log.Exception(e);
                isListening = false;
                return;
            }

            networkManager.tickSystem.onTick += OnTick;
        }
        
        private void OnTick()
        {
            var tick = networkManager.tick;
            if (tick % 30 == 0)
            {
                var message = new TimeSyncMessage();
                message.tick = tick;

                SendToAll(message);
            }
        }

        internal void EarlyUpdate()
        {
            networkConnectionCopy.Clear();
            networkConnectionCopy.AddRange(networkConnections.Values);
            foreach (var connection in networkConnectionCopy)
            {
                connection.EarlyUpdate();
            }
        }

        internal void LateUpdate()
        {
            networkConnectionCopy.Clear();
            networkConnectionCopy.AddRange(networkConnections.Values);
            foreach (var connection in networkConnectionCopy)
            {
                connection.LateUpdate();
            }
        }
        
        private void OnConnectionConnected(int channelId)
        {
            if (CheckAllowConnection(channelId))
            {
                var connection = new NetworkConnectionToClient(networkManager, channelId);
                OnConnectionConnected(connection);
            }
            else
            {
                networkManager.connectionManager.DisconnectChannel(channelId);
            }
        }

        internal void HostConnectionConnected()
        {
            localConnection = new LocalConnectionToClient(networkManager, NetworkManager.NetworkServerChannelId);
            OnConnectionConnected(localConnection);
        }

        private void OnConnectionConnected(NetworkConnectionToClient connection)
        {
            networkConnections.Add(connection.channelId, connection);
            networkManager.OnServerConnectedEvent(connection);
        }

        private bool CheckAllowConnection(int channelId)
        {
            if (networkConnections.ContainsKey(channelId))
            {
                Log.ErrorFormat("already exist connection:{0}", channelId);
                return false;
            }

            return true;
        }

        internal void OnConnectionDataReceived(int channelId, byte[] payload, int offset, int count)
        {
            if (networkConnections.TryGetValue(channelId, out var connection))
            {
                connection.ReceivedMessage(payload, offset, count);
            }
            else
            {
                Log.WarningFormat("no exist connection for:{0}", channelId);
            }
        }

        internal void OnConnectionDisconnected(int channelId)
        {
            if (networkConnections.TryGetValue(channelId, out var connection))
            {
                OnConnectionDisconnected(connection);
            }
        }

        internal void OnConnectionDisconnected(NetworkConnectionToClient connection)
        {
            connection.isReady = false;
            networkManager.OnServerDisconnectedEvent(connection);

            DestroyPlayerForConnection(connection);
            networkConnections.Remove(connection.channelId);
            connection.Cleanup();
        }
        
        internal void SetClientReady(NetworkConnectionToClient connection)
        {
            connection.isReady = true;
            SpawnObserversForConnection(connection);
        }

        internal void SetClientNotReady(NetworkConnectionToClient connection)
        {
            connection.isReady = false;
            connection.ClearObserving();

            var message = new NotReadyMessage();
            connection.Send(message);
        }

        public void AddPlayerForConnection(NetworkConnectionToClient connection, NetworkObject networkObject)
        {
            if (connection.playerObject != null)
            {
                Log.Error("there is already a player for this connection.");
                return;
            }

            networkObject.isPlayerObject = true;
            connection.playerObject = networkObject;
            
            if (networkObject.isSpawned)
            {
                networkObject.SetOwnerConnection(connection);
                spawnManager.SendSpawnMessageTo(networkObject, connection);
            }
            else
            {
                SpawnNetworkObject(networkObject, connection);
            }
        }

        private void DestroyPlayerForConnection(NetworkConnectionToClient connection)
        {
            connection.DestroyOwnedObjects();
            connection.ClearObserving();
            //connection.playerObject = null;
        }

        internal void SpawnNetworkObject(NetworkObject networkObject, NetworkConnectionToClient connection)
        {
            if (spawnManager.SpawnNetworkObject(networkObject))
            {
                networkObject.isServer = true;
                networkObject.ownerConnection = connection;
                networkObject.OnStartServer();
                RebuildObserver(networkObject);
            }
        }

        private void RebuildObserver(NetworkObject networkObject)
        {
            foreach (var connection in networkConnections.Values)
            {
                if (connection.isReady)
                {
                    networkObject.AddObserver(connection);
                }
            }
        }

        internal void ShowNetworkObjectForConnection(NetworkObject networkObject, NetworkConnectionToClient connection)
        {
            if (connection.isReady)
            {
                spawnManager.SendSpawnMessageTo(networkObject, connection);
            }
        }

        internal void HideNetworkObjectForConnection(NetworkObject networkObject, NetworkConnectionToClient connection)
        {
            if (connection.isReady)
            {
                spawnManager.SendDespawnMessageTo(networkObject, connection);
            }
        }

        internal void SpawnObserversForConnection(NetworkConnectionToClient connection)
        {
            if (!connection.isReady)
            {
                return;
            }

            foreach (var networkObject in spawnManager.spawnedNetworkObjectList)
            {
                networkObject.AddObserver(connection);
            }
        }

        internal void DespawnNetworkObject(NetworkObject networkObject)
        {
            if (networkObject == null)
            {
                Log.Error("can't despawn null objet");
                return;
            }

            networkObject.OnStopServer();
            if (isClientListening)
            {
                networkObject.OnStopHost();
                NetworkClient.InvokeNetworkStopCallbacks(networkObject);
            }
            
            DespawnNetworkObjectInternal(networkObject);
            spawnManager.DestroyNetworkObject(networkObject);
        }

        private void DespawnNetworkObjectInternal(NetworkObject networkObject)
        {
            var message = new DestroyObjectMessage();
            message.networkObjectId = networkObject.networkObjectId;
            SendToObservers(networkObject, in message, sendToLocal:true);

            if (networkObject.isOwnerPlayerObject)
            {
                networkObject.ownerConnection.playerObject = null;
            }

            networkObject.ownerConnection = null;
            
            networkObject.ClearObserver(false);
            networkObject.Clear();
            spawnManager.DespawnNetworkObject(networkObject);
        }

        private void SpawnSceneNetworkObjects()
        {
            var networkObjects = Object.FindObjectsOfType<NetworkObject>(true);
            foreach (var networkObject in networkObjects)
            {
                if (networkObject.isSpawned || networkObject.sceneId == 0 || !networkObject.gameObject.activeInHierarchy)
                {
                    continue;
                }

                SpawnNetworkObject(networkObject, null);
            }
        }
        
        private void RegisterConnectionEvent()
        {
            var connectionManager = networkManager.connectionManager;
            connectionManager.onConnected += OnConnectionConnected;
            connectionManager.onDataReceived += OnConnectionDataReceived;
            connectionManager.onDisconnected += OnConnectionDisconnected;
        }

        private void UnregisterConnectionEvent()
        {
            if (networkManager == null)
            {
                return;
            }
            
            var connectionManager = networkManager.connectionManager;
            if (connectionManager != null)
            {
                connectionManager.onConnected -= OnConnectionConnected;
                connectionManager.onDataReceived -= OnConnectionDataReceived;
                connectionManager.onDisconnected -= OnConnectionDisconnected;
            }
        }
        
        public void SendToObservers<T>(NetworkObject networkObject, in T message, bool onlyReady = true, bool sendToLocal = false) where T : INetworkMessage
        {
            using var pooled = BufferPool.GetWriter();
            var writer = pooled.writer;
            networkManager.messageManager.Serialize(message, ref writer);
            foreach (var connection in networkObject.observers.Values)
            {
                if (onlyReady && !connection.isReady)
                {
                    continue;
                }

                if (!sendToLocal && connection.isLocalConnection)
                {
                    continue;
                }
                
                connection.Send(in writer);
            }
        }

        public void SendToAll<T>(in T message, bool onlyReady = true, bool sendToLocal = false) where T : INetworkMessage
        {
            foreach (var connection in networkConnections.Values)
            {
                if (onlyReady && !connection.isReady)
                {
                    continue;
                }

                if (!sendToLocal && connection.isLocalConnection)
                {
                    continue;
                }
                
                connection.Send(message);
            }
        }

        internal void SetAllClientsNotReady()
        {
            foreach (var connection in networkConnections.Values)
            {
                SetClientNotReady(connection);
            }
        }

        internal void DestroyAllPlayerObject()
        {
            foreach (var connection in networkConnections.Values)
            {
                DestroyPlayerForConnection(connection);
            }
        }
        
        internal void DisconnectConnection(NetworkConnectionToClient connection, string reason)
        {
            var message = new DisconnectReasonMessage();
            message.reason = reason;
            connection.Send(message);
            
            connection.ProcessSendMessageQueue();
            connection.Disconnect();
        }

        internal void OnStartSceneProcess(string sceneName, SceneOperation sceneOperation)
        {
            if (sceneOperation == SceneOperation.Unload)
            {

            }
            else
            {
                var message = new SceneMessage();
                message.sceneName = sceneName;
                message.sceneOperation = sceneOperation;
                SendToAll(message, sendToLocal:true);
                
                if (sceneOperation == SceneOperation.Single)
                {
                    isLoadingScene = true;
                    SetAllClientsNotReady();
                    DestroyAllPlayerObject();
                    DespawnAllNetworkObjects();
                }
            }
        }

        internal void OnEndSceneProcess(SceneOperation sceneOperation)
        {
            if (sceneOperation == SceneOperation.Unload)
            {
                
            }
            else
            {
                if (sceneOperation == SceneOperation.Single)
                {
                    isLoadingScene = false;
                }

                SpawnSceneNetworkObjects();
            }
        }

        internal void DisconnectAll()
        {
            networkConnectionCopy.Clear();
            networkConnectionCopy.AddRange(networkConnections.Values);
            foreach (var connection in networkConnectionCopy)
            {
                connection.Disconnect();
            }
            
            networkConnections.Clear();
        }

        internal void DespawnAllNetworkObjects()
        {
            spawnManager.ServerDespawnAllNetworkObjects();
        }
        
        internal void Shutdown()
        {
            DisconnectAll();
            UnregisterConnectionEvent();
            DespawnAllNetworkObjects();
            
            networkManager.tickSystem.onTick -= OnTick;

            isListening = false;
            networkManager = null;
            spawnManager = null;
            localConnection = null;
        }
        
        #if UNITY_EDITOR
        internal void ToString(System.Text.StringBuilder stringBuilder)
        {
            foreach (var connection in networkConnections.Values)
            {
                connection.ToString(stringBuilder);
                stringBuilder.AppendLine();
            }
        }
        #endif
    }
}