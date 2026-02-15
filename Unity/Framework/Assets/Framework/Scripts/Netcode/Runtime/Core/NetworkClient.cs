using System;
using Framework.Logger;
using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    public class NetworkClient
    {
        internal NetworkManager networkManager;
        private NetworkSpawnManager spawnManager;
        private ConnectState connectState = ConnectState.None;
        internal NetworkConnectionToServer connection;

        public bool isLoadingScene { get; private set; }
        public NetworkObject playerObject
        {
            get
            {
                if (!isConnected)
                {
                    throw new Exception("client is not connected");
                }
                
                return connection.playerObject;
            }
            internal set
            {
                if (!isConnected)
                {
                    throw new Exception("client is not connected");
                }
                
                connection.playerObject = value;
            }
        }

        public bool isConnected
        {
            get
            {
                return connectState == ConnectState.Connected;
            }
        }

        public bool isConnecting
        {
            get
            {
                return connectState == ConnectState.Connecting;
            }
        }

        public bool isReady
        {
            get
            {
                if (isConnected)
                { 
                    return connection.isReady;
                }

                return false;
            }
            set
            {
                if (isConnected)
                {
                    connection.isReady = value;
                }
            }
        }

        public bool isListening
        {
            get
            {
                return isConnecting || isConnected;
            }
        }

        public float rtt
        {
            get
            {
                if (isConnected)
                {
                    return connection.rtt;
                }

                return 0;
            }
        }

        public float rttDeviation
        {
            get
            {
                if (isConnected)
                {
                    return connection.rttDeviation;
                }

                return 0;
            }
        }
        
        internal void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            spawnManager = networkManager.spawnManager;
            if (networkManager.hasAuthenticator)
            {
                networkManager.authenticator.onClientAuthenticated.AddListener(OnClientAuthenticated);
            }
        }
        
        public void Connect()
        {
            try
            {
                networkManager.connectionManager.StartClient();
                connectState = ConnectState.Connecting;
                RegisterConnectionEvent();
            }
            catch (Exception e)
            {
                Log.Exception(e);
                connectState = ConnectState.None;
            }
        }

        public void ConnectHost()
        {
            var conn = new LocalConnectionToServer(networkManager, NetworkManager.NetworkServerChannelId);
            OnConnectionConnected(conn);
        }
        
        public void EarlyUpdate()
        {
            if (isConnected)
            {
                connection.EarlyUpdate();
            }
        }

        public void LateUpdate()
        {
            if (isConnected)
            {
                connection.LateUpdate();
            }
        }

        internal void SpawnNetworkObject(in SceneObject sceneObject)
        {
            bool isCreate;
            if (spawnManager.FindSpawnedNetworkObject(sceneObject.networkObjectId, out var networkObject))
            {
                isCreate = false;
            }
            else
            {
                isCreate = true;
                if (sceneObject.isPlayerObject)
                {
                    networkObject = networkManager.InstantiatePlayer();
                }
                else if (sceneObject.sceneId != 0)
                {
                    networkObject = spawnManager.FindSceneNetworkObject(sceneObject.sceneId);
                }
                else
                {
                    networkObject = spawnManager.CreateNetworkObject(sceneObject.assetId);
                }

                if (networkObject != null)
                {
                    spawnManager.SpawnNetworkObject(networkObject, sceneObject.networkObjectId);
                }
            }
            
            if (networkObject != null)
            {
                networkObject.isServer = false;
                networkObject.isClient = true;
                networkObject.isOwned = sceneObject.isOwned;
                networkObject.isPlayerObject = sceneObject.isPlayerObject;

                var isLocalPlayer = sceneObject.isLocalPlayer;
                networkObject.isLocalPlayer = isLocalPlayer;
                if (sceneObject.hasTransformData)
                {
                    sceneObject.transformData.SetTo(networkObject.transform);
                }
                
                if (isLocalPlayer)
                {
                    playerObject = networkObject;
                }

                using var reader = new BufferReader(sceneObject.payload.Array);
                networkObject.SynchronizeNetworkBehaviours(reader);

                if (isCreate)
                {
                    if (isLocalPlayer)
                    {
                        networkManager.InvokeClientCreatePlayer();
                    }
                    
                    InvokeNetworkStartCallbacks(networkObject);
                }
                
                networkObject.NotifyAuthority();
            }
            else
            {
                Log.ErrorFormat("Spawn NetworkObject failed:networkObjectId:{0}, assetId:{1}, sceneId:{2}", sceneObject.networkObjectId, sceneObject.assetId, sceneObject.sceneId);
            }
        }

        internal static void InvokeNetworkStartCallbacks(NetworkObject networkObject)
        {
            networkObject.OnStartClient();
            if (networkObject.isLocalPlayer)
            {
                networkObject.OnStartLocalPlayer();
            }
        }
        
        internal static void InvokeNetworkStopCallbacks(NetworkObject networkObject)
        {
            networkObject.OnStopClient();
            if (networkObject.isLocalPlayer)
            {
                networkObject.OnStopLocalPlayer();
            }

            if (networkObject.isOwned)
            {
                networkObject.OnStopAuthority();
            }
        }

        internal void DespawnNetworkObject(uint networkObjectId)
        {
            if (spawnManager.FindSpawnedNetworkObject(networkObjectId, out var networkObject))
            {
                DespawnNetworkObject(networkObject);
            }
            else
            {
                Log.ErrorFormat("DespawnNetworkObject failed:{0}", networkObjectId);
            }
        }

        internal void DespawnNetworkObject(NetworkObject networkObject)
        {
            InvokeNetworkStopCallbacks(networkObject);

            if (networkObject.isLocalPlayer && playerObject == networkObject)
            {
                playerObject = null;
            }
            
            spawnManager.DespawnNetworkObject(networkObject);
            networkObject.Clear();
            
            spawnManager.DestroyNetworkObject(networkObject);
        }
        
        private void RegisterConnectionEvent()
        {
            var connectionManager = networkManager.connectionManager;
            connectionManager.onConnected += OnConnectionConnected;
            connectionManager.onDataReceived += OnConnectionDataReceived;
            connectionManager.onDisconnected += OnConnectionDisconnected;
        }
        
        private void OnConnectionConnected(int channelId)
        {
            var conn = new NetworkConnectionToServer(networkManager, channelId);
            OnConnectionConnected(conn);
        }

        private void OnConnectionConnected(NetworkConnectionToServer conn)
        {
            connectState = ConnectState.Connected;

            connection = conn;
            networkManager.OnClientConnectedEvent();

            if (networkManager.hasAuthenticator)
            {
                networkManager.authenticator.ClientAuthenticate();
            }
            else
            {
                OnClientAuthenticated();
            }
        }

        private void OnClientAuthenticated()
        {
            connection.isAuthenticated = true;
            networkManager.OnClientAuthenticatedEvent();
            
            PrepareToSpawnSceneObjects();
            
            var message = new ConnectionRequestMessage();
            connection.Send(message);
            
            message.Dispose();
        }

        internal void Ready()
        {
            if (isReady)
            {
                Log.Error("NetworkClient is already ready.");
                return;
            }

            ReadyInternal();
        }

        internal void NotReady()
        {
            isReady = false;
        }

        private void ReadyInternal()
        {
            isReady = true;
            var message = new ReadyMessage();
            Send(message);
        }
        
        internal void OnConnectionDataReceived(int channelId, byte[] payload, int offset, int count)
        {
            if (channelId == connection.channelId)
            {
                connection.ReceivedMessage(payload, offset, count);
            }
        }
        
        internal void OnConnectionDisconnected(int channelId)
        {
            if (connectState == ConnectState.Disconnected)
            {
                return;
            }

            isReady = false;
            networkManager.OnClientDisconnectedEvent();
            
            connectState = ConnectState.Disconnected;
            if (connection != null)
            {
                connection.Cleanup();
            }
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

        public void Send<T>(in T message) where T : INetworkMessage
        {
            if (isConnected)
            {
                connection.Send(message);
            }
        }
        
        internal void OnStartSceneProcess(SceneOperation sceneOperation)
        {
            if (sceneOperation == SceneOperation.Single)
            {
                isLoadingScene = true;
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
                    if (!isReady)
                    {
                        ReadyInternal();
                    }
                }

                PrepareToSpawnSceneObjects();
            }
        }
        
        private void PrepareToSpawnSceneObjects()
        {
            var networkObjects = UnityEngine.Object.FindObjectsOfType<NetworkObject>();
            foreach (var networkObject in networkObjects)
            {
                if (networkObject.isSpawned || !networkObject.isSceneObject)
                {
                    continue;
                }

                if (networkObject.serverOnly && !networkManager.isServer)
                {
                    networkObject.gameObject.SetActive(false);
                    continue;
                }

                spawnManager.AddSpawnableSceneNetworkObject(networkObject);
            }
        }

        public void Disconnect()
        {
            if (connection != null)
            {
                connection.Disconnect();
            }
            else
            {
                networkManager.OnClientDisconnectedEvent();
            }
        }

        internal void DespawnAllNetworkObjects()
        {
            spawnManager.ClientDespawnAllNetworkObjects();
        }
        
        internal void Shutdown()
        {
            UnregisterConnectionEvent();
            connectState = ConnectState.None;
            if (connection != null)
            {
                connection.Cleanup();
                connection = null;
                Debug.LogError("Shutdown");
            }

            networkManager = null;
            spawnManager = null;
        }

#if UNITY_EDITOR
        internal void ToString(System.Text.StringBuilder stringBuilder)
        {
            if (isConnected)
            {
                stringBuilder.AppendFormat("ConnectState:{0}, isAuthenticated:{1}, isReady:{2}, playerObject:{3}, rtt:{4}", connectState, connection.isAuthenticated, isReady, playerObject == null ? "0" : playerObject.networkObjectId, rtt);
            }
            else
            {
                stringBuilder.AppendFormat("ConnectState:{0}", connectState);
            }
        }
#endif
    }
    
    internal enum ConnectState 
    {
        None,
        Connecting,
        Connected,
        Disconnected,
    }
}