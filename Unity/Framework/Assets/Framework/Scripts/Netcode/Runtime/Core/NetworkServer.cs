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
        internal readonly Dictionary<int, NetworkConnectionToClient> networkConnections = new Dictionary<int, NetworkConnectionToClient>();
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
            
            if (networkManager.hasAuthenticator)
            {
                networkManager.authenticator.onServerAuthenticated.AddListener(OnServerAuthenticated);
            }
        }

        internal void Listen()
        {
            try
            {
                networkManager.connectionManager.StartServer();
                isListening = true;
                
                SpawnSceneNetworkObjects();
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
            if (tick % networkManager.timeSystem.timeSyncFrequencyTicks == 0)
            {
                var message = new TimeSyncMessage();
                message.tick = tick;

                SendToAll(message);
                
                message.Dispose();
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

            if (!networkManager.hasAuthenticator)
            {
                OnServerAuthenticated(connection);
            }
        }

        private bool CheckAllowConnection(int channelId)
        {
            if (networkConnections.ContainsKey(channelId))
            {
                Log.ErrorFormat("already exist connection:{0}", channelId);
                return false;
            }

            if (networkConnections.Count >= networkManager.networkConfig.maxPlayer)
            {
                return false;
            }
            
            return true;
        }

        private void OnServerAuthenticated(NetworkConnectionToClient connection)
        {
            connection.isAuthenticated = true;
            networkManager.OnServerAuthenticatedEvent(connection);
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

            //DestroyNetworkObjectForConnection(connection);
            connection.DestroyNetworkObjects();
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

            if (networkObject.ownerClient != null && networkObject.ownerClient != connection)
            {
                Log.Error("Cannot add player for connection. New player is already owned by a different connection");
                return;
            }

            networkObject.isPlayerObject = true;
            connection.playerObject = networkObject;
            
            if (networkObject.isSpawned)
            {
                networkObject.ownerConnection = connection;
                OnNetworkObjectPlayerChange(networkObject);
            }
            else
            {
                SpawnNetworkObject(networkObject, connection);
            }
        }
        
        public void RemovePlayerForConnection(NetworkConnectionToClient connection)
        {
            var networkObject = connection.playerObject;
            if (networkObject == null)
            {
                Log.Error("there is no player for this connection.");
                return;
            }

            networkObject.isPlayerObject = false;
            connection.playerObject = null;
            
            OnNetworkObjectPlayerChange(networkObject);
        }

        public void ReplacePlayerForConnection(NetworkConnectionToClient connection, NetworkObject networkObject)
        {
            if (networkObject == null)
            {
                Log.Error("replace networkObject is null. Use RemovePlayerForConnection() instead.");
                return;
            }

            var playerObject = connection.playerObject;
            if (playerObject == networkObject)
            {
                return;
            }

            if (networkObject.ownerClient != null && networkObject.ownerClient != connection)
            {
                Log.Error("Cannot replace player for connection. New player is already owned by a different connection");
                return;
            }

            networkObject.isPlayerObject = true;
            networkObject.ownerConnection = connection;
            connection.playerObject = networkObject;
            if (playerObject != null)
            {
                playerObject.isPlayerObject = false;
                OnNetworkObjectPlayerChange(playerObject);
            }

            OnNetworkObjectPlayerChange(networkObject);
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
                if (connection.isReady && networkObject.CheckVisibility(connection))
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
                if (networkObject.CheckVisibility(connection))
                {
                    networkObject.AddObserver(connection);
                }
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
            spawnManager.DespawnNetworkObject(networkObject);
            networkObject.Clear();
        }

        private void SpawnSceneNetworkObjects()
        {
            var networkObjects = Object.FindObjectsOfType<NetworkObject>(true);
            foreach (var networkObject in networkObjects)
            {
                if (networkObject.isSpawned || !networkObject.isSceneObject)
                {
                    continue;
                }

                if (networkObject.gameObject.activeInHierarchy)
                {
                    SpawnNetworkObject(networkObject, null);
                }
                else
                {
                    spawnManager.AddSpawnableSceneNetworkObject(networkObject);
                }
            }
        }

        internal void OnNetworkObjectPlayerChange(NetworkObject networkObject)
        {
            if (!networkObject.isSpawned || networkObject.serverOnly || !networkObject.hasObserver)
            {
                return;
            }

            var message = new ChangeObjectPlayerMessage();
            message.networkObjectId = networkObject.networkObjectId;
            message.isPlayerObject = networkObject.isPlayerObject;
            
            foreach (var connection in networkObject.observers.Values)
            {
                if (!connection.isReady)
                {
                    continue;
                }

                message.isOwned = networkObject.ownerConnection == connection;
                message.isLocalPlayer = connection.playerObject == networkObject;
                connection.Send(message);
            }
        }

        internal void OnNetworkObjectAuthorityChange(NetworkObject networkObject, NetworkConnectionToClient connection)
        {
            if (!networkObject.isSpawned || networkObject.serverOnly)
            {
                return;
            }

            if (!connection.observingNetworkObjects.Contains(networkObject))
            {
                return;
            }

            var message = new ChangeObjectOwnerMessage();
            message.networkObjectId = networkObject.networkObjectId;
            message.isOwned = networkObject.ownerConnection == connection;

            connection.Send(message);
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
        
        public void SendToObservers<T>(NetworkBehaviour networkBehaviour, in T message, bool onlyReady = true, bool sendToLocal = false, bool sendToOwner = true) where T : INetworkMessage
        {
            SendToObservers(networkBehaviour.networkObject, in message, onlyReady, sendToLocal, sendToOwner);
        }
        
        public void SendToObservers<T>(NetworkObject networkObject, in T message, bool onlyReady = true, bool sendToLocal = false, bool sendToOwner = true) where T : INetworkMessage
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

                if (!sendToOwner && connection == networkObject.ownerClient)
                {
                    continue;
                }
                
                connection.Send(in writer);
            }
        }

        public void SendToAll<T>(in T message, bool onlyReady = true, bool sendToLocal = false) where T : INetworkMessage
        {
            using var pooled = BufferPool.GetWriter();
            var writer = pooled.writer;
            networkManager.messageManager.Serialize(message, ref writer);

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
                
                connection.Send(in writer);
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
                //DestroyNetworkObjectForConnection(connection);
                connection.DestroyNetworkObjects();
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
                var sceneData = new SceneData(sceneName, sceneOperation);
                message.sceneData = sceneData;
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

        public void GetNetworkConnections(List<NetworkConnection> outNetworkConnections)
        {
            if (outNetworkConnections == null)
            {
                return;
            }

            foreach (var connection in networkConnections.Values)
            {
                outNetworkConnections.Add(connection);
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