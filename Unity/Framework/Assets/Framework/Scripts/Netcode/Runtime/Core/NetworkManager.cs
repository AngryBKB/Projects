using System;
using System.Net;
using System.Runtime.CompilerServices;
using Framework.Logger;
using UnityEngine;
using Framework.Network;
using Exception = System.Exception;

namespace Framework.Netcode
{
    public class NetworkManager : MonoBehaviour, INetworkUpdateSystem
    {
        [SerializeField]
        public NetworkConfig networkConfig = new NetworkConfig()
        {
            tickRate = 30,
            ip = "127.0.0.1",
            port = 44444,
            autoCreatePlayer = true,
            maxPlayer = 4
        };

        public readonly NetworkConnectionManager connectionManager = new NetworkConnectionManager();
        public NetworkServer networkServer;
        public NetworkClient networkClient;
        public NetworkTimeSystem timeSystem { get; private set; }
        internal NetworkSceneManager sceneManager;
        public IRealTimeProvider realTimeProvider { get; private set; }
        public NetworkMessageManager messageManager { get; private set; }
        public NetworkSpawnManager spawnManager { get; private set; }
        public NetworkPrefabHandler prefabHandler { get; private set; }
        public NetworkManagerMode networkManagerMode { get; private set; }
        internal NetworkBehaviourUpdater behaviourUpdater { get; private set; }
        public CustomMessageManager customMessageManager { get; private set; }
        internal bool hasAuthenticator;

        public NetworkAuthenticator authenticator
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return networkConfig.authenticator;
            }
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            set
            {
                if (isListening)
                {
                    throw new Exception("Cannot set authenticator while listening");
                }
                
                networkConfig.authenticator = value;
            }
        }

        public const int NetworkServerChannelId = 0;
        
        private static NetworkManager instance;

        public static NetworkManager Instance
        {
            get
            {
                return instance;
            }
        }

        public event Action onInitializeEvent;

        public event Action onShutdownEvent;
        
        public event Action onStartHostEvent;

        public event Action onStopHostEvent;

        public event Action onStartServerEvent;

        public event Action onStopServerEvent;

        public event Action<NetworkConnectionToClient> onServerConnectedEvent;
        
        public event Action<NetworkConnectionToClient> onServerDisconnectedEvent;

        public event Action<NetworkConnectionToClient> onServerAuthenticatedEvent;

        public event Action<NetworkConnectionToClient> onServerCreatePlayer;

        public event Action onClientCreatePlayer;

        public event Action onStartClientEvent;

        public event Action onStopClientEvent;

        public event Action onClientConnectedEvent;

        public event Action onClientDisconnectedEvent;
        
        public event Action onClientAuthenticatedEvent;

        public event Action<string> onServerSceneChangedEvent;
        
        public event Action<string> onClientSceneChangedEvent;

        public bool isServer
        {
            get
            {
                return networkServer != null && networkServer.isListening;
            }
        }
        
        public bool isClient
        {
            get
            {
                return networkClient != null && networkClient.isListening;
            }
        }

        public bool isHost
        {
            get
            {
                return isServer && isClient;
            }
        }

        public bool isListening
        {
            get
            {
                return isClient || isServer;
            }
        }

        public int tick
        {
            get
            {
                return serverTime.tick;
            }
        }

        public NetworkTime serverTime
        {
            get
            {
                if (timeSystem != null)
                {
                    return timeSystem.serverTime;
                }
                
                return default;
            }
        }

        public NetworkTickSystem tickSystem
        {
            get
            {
                if (timeSystem != null)
                {
                    return timeSystem.tickSystem;
                }
                
                return null;
            }
        }

        public int playerCount
        {
            get
            {
                if (!isServer)
                {
                    throw new Exception("Cannot get player count from client");
                }
                
                return networkServer.networkConnections.Count;
            }
        }
        
        public enum NetworkManagerMode
        {
            None,
            Host,
            Server,
            Client
        }
        
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                OnAwake();
            }
            else if (instance != this)
            {
                Log.WarningFormat("NetworkManager already exists, destroying {0}", gameObject.name);
                Destroy(gameObject);
            }
        }
        
        protected virtual void OnAwake()
        {
            connectionManager.connectionData = ConnectionData.Parse(networkConfig.ip, networkConfig.port);
        }
        
        private void Initialize()
        {
            realTimeProvider = new RealTimeProvider();
            connectionManager.Initialize(NetworkProtocol.Tcp);
            
            timeSystem = isServer ? NetworkTimeSystem.ServerTimeSystem() : NetworkTimeSystem.ClientTimeSystem();
            timeSystem.Initialize(this);
            
            sceneManager = new NetworkSceneManager();
            sceneManager.Initialize(this);
            
            messageManager = new NetworkMessageManager();
            messageManager.Initialize(this);

            prefabHandler = new NetworkPrefabHandler();
            
            spawnManager = new NetworkSpawnManager();
            spawnManager.Initialize(this);

            behaviourUpdater = new NetworkBehaviourUpdater();
            behaviourUpdater.Initialize(this);

            customMessageManager = new CustomMessageManager();
            customMessageManager.Initialize(this);

            if (authenticator != null)
            {
                hasAuthenticator = true;
                authenticator.Initialize(this);
            }
            else
            {
                hasAuthenticator = false;
            }
            
            this.RegisterNetworkUpdate(NetworkUpdateStage.EarlyUpdate);
            this.RegisterNetworkUpdate(NetworkUpdateStage.PreUpdate);
            this.RegisterNetworkUpdate(NetworkUpdateStage.PostLateUpdate);

            InvokeOnInitialize();
        }

        private bool CanStartAs(NetworkManagerMode mode)
        {
            if (isListening)
            {
                Log.WarningFormat("Cannot start {0} while an instance is already running", mode.ToString());
                return false;
            }

            return true;
        }

        public bool StartServer(string ip, int port)
        {
            var connectionData = ConnectionData.Parse(ip, port);
            return StartServer(connectionData);
        }

        public bool StartServer(IPAddress ip, int port)
        {
            var connectionData = ConnectionData.Parse(ip, port);
            return StartServer(connectionData);
        }

        public bool StartServer(in ConnectionData connectionData)
        {
            connectionManager.connectionData = connectionData;
            return StartServer();
        }
        
        public bool StartServer()
        {
            if (!CanStartAs(NetworkManagerMode.Server))
            {
                return false;
            }

            networkManagerMode = NetworkManagerMode.Server;
            Initialize();
            SetupServer();

#if UNITY_EDITOR || NETCODE_DEBUG
            if (isListening)
            {
                NetworkDebug.SetValue("Mode", networkManagerMode);
            }
#endif
            return isListening;
        }

        private void StopServer()
        {
            if (!isServer)
            {
                return;
            }
            
            networkServer.Shutdown();
            networkServer = null;

            InvokeStopServer();
            ShutdownInternal();
        }

        private void SetupServer()
        {
            networkServer = new NetworkServer();
            networkServer.Initialize(this);
            networkServer.Listen();

            if (networkServer.isListening)
            {
                InvokeStartServer();
            }
            else
            {
                networkServer.Shutdown();
                networkServer = null;
                ShutdownInternal();
            }
        }
        
        public bool StartHost(string ip, int port)
        {
            var connectionData = ConnectionData.Parse(ip, port);
            return StartHost(connectionData);
        }
        
        public bool StartHost(IPAddress ip, int port)
        {
            var connectionData = ConnectionData.Parse(ip, port);
            return StartHost(connectionData);
        }
        
        public bool StartHost(in ConnectionData connectionData)
        {
            connectionManager.connectionData = connectionData;
            return StartHost();
        }

        public bool StartHost()
        {
            if (!CanStartAs(NetworkManagerMode.Host))
            {
                return false;
            }

            networkManagerMode = NetworkManagerMode.Host;
            
            Initialize();
            SetupServer();
            if (isServer)
            {
                InvokeStartHost();
                
                SetupClientHost();
                InvokeStartClient();
            }

#if UNITY_EDITOR || NETCODE_DEBUG
            if (isListening)
            {
                NetworkDebug.SetValue("Mode", networkManagerMode);
            }
#endif
            
            return isListening;
        }

        private void SetupClientHost()
        {
            networkClient = new NetworkClient();
            networkClient.Initialize(this);

            networkServer.HostConnectionConnected();
            networkClient.ConnectHost();
        }

        private void StopHost()
        {
            if (isHost)
            {
                StopClient();
                InvokeStopHost();
                StopServer();
            }
        }

        public bool StartClient(string ip, int port)
        {
            var connectionData = ConnectionData.Parse(ip, port);
            return StartClient(connectionData);
        }
        
        public bool StartClient(IPAddress ip, int port)
        {
            var connectionData = ConnectionData.Parse(ip, port);
            return StartClient(connectionData);
        }
        
        public bool StartClient(in ConnectionData connectionData)
        {
            connectionManager.connectionData = connectionData;
            return StartClient();
        }

        public bool StartClient()
        {
            if (!CanStartAs(NetworkManagerMode.Client))
            {
                return false;
            }

            networkManagerMode = NetworkManagerMode.Client;
            Initialize();
            SetupClient();
            
#if UNITY_EDITOR || NETCODE_DEBUG
            if (isListening)
            {
                NetworkDebug.SetValue("Mode", networkManagerMode);
            }
#endif
            
            return isListening;
        }

        private void SetupClient()
        {
            networkClient = new NetworkClient();
            networkClient.Initialize(this);
            networkClient.Connect();

            if (networkClient.isListening)
            {
                InvokeStartClient();
            }
            else
            {
                networkClient.Shutdown();
                networkClient = null;
                ShutdownInternal();
            }
        }

        private void StopClient()
        {
            if (!isClient)
            {
                return;
            }
            
            networkClient.Disconnect();
        }
        
        public void NetworkUpdate(NetworkUpdateStage updateStage)
        {
            switch (updateStage)
            {
                case NetworkUpdateStage.EarlyUpdate:
                    EarlyUpdate();
                    break;
                case NetworkUpdateStage.PreUpdate:
                    PreUpdate();
                    break;
                case NetworkUpdateStage.PostLateUpdate:
                    PostLateUpdate();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(updateStage), updateStage, null);
            }
        }

        protected virtual void EarlyUpdate()
        {
            if (networkServer != null)
            {
                networkServer.EarlyUpdate();
            }

            if (networkClient != null)
            {
                networkClient.EarlyUpdate();
            }
        }

        protected virtual void PreUpdate()
        {
            timeSystem.Update();
        }

        protected virtual void PostLateUpdate()
        {
            behaviourUpdater.Update();

            if (networkServer != null)
            {
                networkServer.LateUpdate();
            }

            if (networkClient != null)
            {
                networkClient.LateUpdate();
            }
            
            connectionManager.Update();
        }
        
        public void Spawn(NetworkObject networkObject)
        {
            SpawnInternal(networkObject, null);
        }

        public void Spawn(NetworkBehaviour networkBehaviour)
        {
            SpawnInternal(networkBehaviour.networkObject, null);
        }
        
        public void Spawn(NetworkObject networkObject, NetworkConnectionToClient spawnConnection)
        {
            SpawnInternal(networkObject, spawnConnection);
        }

        public void Spawn(NetworkBehaviour networkBehaviour, NetworkConnectionToClient spawnConnection)
        {
            SpawnInternal(networkBehaviour.networkObject, spawnConnection);
        }
        
        private void SpawnInternal(NetworkObject networkObject, NetworkConnectionToClient connection)
        {
            if (!isServer)
            {
                throw new Exception($"Only server can spawn {nameof(NetworkObject)}s");
            }
        
            networkServer.SpawnNetworkObject(networkObject, connection);
        }
        
        public void Despawn(NetworkObject networkObject)
        {
            if (networkObject.networkManager != this)
            {
                throw new Exception($"NetworkObject {networkObject} not belongs to this NetworkManager");
            }
            
            if (!isServer)
            {
                throw new Exception("only server can Despawn Object");
            }

            networkServer.DespawnNetworkObject(networkObject);
        }
        
        internal void ServerSetConnectionReady(NetworkConnectionToClient connection)
        {
            if (!isServer)
            {
                throw new Exception("not server");
            }

            networkServer.SetClientReady(connection);
            ServerAddPlayer(connection);
        }

        private void ServerAddPlayer(NetworkConnectionToClient connection)
        {
            if (!networkConfig.autoCreatePlayer)
            {
                return;
            }

            if (connection.playerObject != null)
            {
                Log.Error("there is already a player for this connection.");
                return;
            }

            var playerPrefab = networkConfig.playerPrefab;
            if (playerPrefab == null)
            {
                Log.Error("the PlayerPrefab is empty, create player failed.");
                return;
            }

            if (!playerPrefab.TryGetComponent(out NetworkObject _))
            {
                Log.Error("the PlayerPrefab does not have a NetworkObject component, create player failed.");
                return;
            }
            
            ServerCreatePlayerForConnection(connection);
            InvokeServerCreatePlayer(connection);
            if (connection.isLocalConnection)
            {
                InvokeClientCreatePlayer();
            }
        }

        protected virtual void ServerCreatePlayerForConnection(NetworkConnectionToClient connection)
        {
            var networkObject = InstantiatePlayer();
            OnServerCreatePlayerForConnection(connection, networkObject);
            networkServer.AddPlayerForConnection(connection, networkObject);

#if UNITY_EDITOR
            networkObject.name = string.Format("{0}[connId={1}]]", networkObject.name, connection.channelId);
#endif
        }

        protected virtual void OnServerCreatePlayerForConnection(NetworkConnectionToClient connection, NetworkObject networkObject)
        {
            
        }

        internal NetworkObject InstantiatePlayer()
        {
            var player = Instantiate(networkConfig.playerPrefab);

#if UNITY_EDITOR
            player.name = networkConfig.playerPrefab.name;
#endif

            var networkObject = player.GetComponent<NetworkObject>();
            return networkObject;
        }

        public void DisconnectConnection(NetworkConnectionToClient connection, string reason = "")
        {
            if (!isServer)
            {
                throw new Exception("only server can disconnect client");
            }

            if (connection.isLocalConnection)
            {
                Log.Warning("Disconnecting the local server-host client is not supported. Use NetworkManager.Shutdown instead.");
                return;
            }

            networkServer.DisconnectConnection(connection, reason);
        }

        internal void OnServerConnectedEvent(NetworkConnectionToClient connection)
        {
            InvokeServerConnected(connection);
        }

        internal void OnServerDisconnectedEvent(NetworkConnectionToClient connection)
        {
            InvokeServerDisconnected(connection);
        }

        internal void OnServerAuthenticatedEvent(NetworkConnectionToClient connection)
        {
            InvokeServerAuthenticated(connection);
        }

        internal void OnClientConnectedEvent()
        {
            InvokeClientConnected();
        }

        internal void OnClientDisconnectedEvent()
        {
            InvokeClientDisconnected();
            InvokeStopClient();

            var clientOnly = !isServer;
            if (clientOnly)
            {
                networkClient.DespawnAllNetworkObjects();
            }
            
            networkClient.Shutdown();
            networkClient = null;
            
            if (clientOnly)
            {
                ShutdownInternal();
            }
        }
        
        internal void OnClientAuthenticatedEvent()
        {
            InvokeClientAuthenticated();
        }
        
        public void LoadScene(string sceneName, bool isAdditive = false)
        {
            var sceneOperation = isAdditive ? SceneOperation.Additive : SceneOperation.Single;
            ProcessScene(sceneName, sceneOperation);
        }

        public void UnloadScene(string sceneName)
        {
            ProcessScene(sceneName, SceneOperation.Unload);
        }

        internal void ProcessScene(string sceneName, SceneOperation sceneOperation)
        {
            OnStartSceneProcess(sceneName, sceneOperation);
            sceneManager.HandleScene(sceneName, sceneOperation);
        }

        private void OnStartSceneProcess(string sceneName, SceneOperation sceneOperation)
        {
            if (isServer)
            {
                networkServer.OnStartSceneProcess(sceneName, sceneOperation);
            }

            if (isClient)
            {
                networkClient.OnStartSceneProcess(sceneOperation);
            }
        }
        
        internal void OnEndSceneProcess(string sceneName, SceneOperation sceneOperation)
        {
            if (isServer)
            {
                networkServer.OnEndSceneProcess(sceneOperation);

                if (sceneOperation == SceneOperation.Single)
                {
                    InvokeServerSceneChanged(sceneName);
                }
            }

            if (isClient)
            {
                networkClient.OnEndSceneProcess(sceneOperation);

                if (sceneOperation == SceneOperation.Single)
                {
                    InvokeClientSceneChanged(sceneName);
                }
            }
        }

#region Event

        private void InvokeOnInitialize()
        {
            if (onInitializeEvent != null)
            {
                onInitializeEvent.Invoke();
            }
            
            OnInitialize();
        }
        
        protected virtual void OnInitialize()
        {
            
        }

        private void InvokeShutdownEvent()
        {
            if (onShutdownEvent != null)
            {
                onShutdownEvent.Invoke();
            }
            
            OnShutdown();
        }
        
        protected virtual void OnShutdown()
        {
            
        }

        private void InvokeStartHost()
        {
            if (onStartHostEvent != null)
            {
                onStartHostEvent.Invoke();
            }
            
            OnStartHost();
        }

        protected virtual void OnStartHost()
        {
            
        }

        private void InvokeStopHost()
        {
            if (onStopHostEvent != null)
            {
                onStopHostEvent.Invoke();
            }

            OnStopHost();
        }

        protected virtual void OnStopHost()
        {
            
        }
        
        private void InvokeStartServer()
        {
            if (onStartServerEvent != null)
            {
                onStartServerEvent.Invoke();
            }

            OnStartServer();
        }

        protected virtual void OnStartServer()
        {
        }

        private void InvokeStopServer()
        {
            if (onStopServerEvent != null)
            {
                onStopServerEvent.Invoke();
            }

            OnStopServer();
        }

        protected virtual void OnStopServer()
        {
        }

        private void InvokeServerConnected(NetworkConnectionToClient connection)
        {
            if (onServerConnectedEvent != null)
            {
                onServerConnectedEvent.Invoke(connection);
            }

            OnServerConnected(connection);
        }

        protected virtual void OnServerConnected(NetworkConnectionToClient connection)
        {
        }

        private void InvokeServerDisconnected(NetworkConnectionToClient connection)
        {
            if (onServerDisconnectedEvent != null)
            {
                onServerDisconnectedEvent.Invoke(connection);
            }

            OnServerDisconnected(connection);
        }

        protected virtual void OnServerDisconnected(NetworkConnectionToClient connection)
        {
            
        }

        private void InvokeServerAuthenticated(NetworkConnectionToClient connection)
        {
            if (onServerAuthenticatedEvent != null)
            {
                onServerAuthenticatedEvent.Invoke(connection);
            }

            OnServerAuthenticated(connection);
        }

        protected virtual void OnServerAuthenticated(NetworkConnectionToClient connection)
        {
            
        }
        
        private void InvokeServerCreatePlayer(NetworkConnectionToClient connection)
        {
            if (onServerCreatePlayer != null)
            {
                onServerCreatePlayer.Invoke(connection);
            }
            
            OnServerCreatePlayer(connection);
        }

        protected virtual void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            
        }

        internal void InvokeClientCreatePlayer()
        {
            if (onClientCreatePlayer != null)
            {
                onClientCreatePlayer.Invoke();
            }

            OnClientCreatePlayer();
        }

        protected virtual void OnClientCreatePlayer()
        {
            
        }
        
        private void InvokeStartClient()
        {
            if (onStartClientEvent != null)
            {
                onStartClientEvent.Invoke();
            }

            OnStartClient();
        }

        protected virtual void OnStartClient()
        {
            
        }

        private void InvokeStopClient()
        {
            if (onStopClientEvent != null)
            {
                onStopClientEvent.Invoke();
            }
            
            OnStopClient();
        }

        protected virtual void OnStopClient()
        {
            
        }
        
        private void InvokeClientConnected()
        {
            if (onClientConnectedEvent != null)
            {
                onClientConnectedEvent.Invoke();
            }

            OnClientConnected();
        }

        protected virtual void OnClientConnected()
        {
            
        }
        
        private void InvokeClientDisconnected()
        {
            if (onClientDisconnectedEvent != null)
            {
                onClientDisconnectedEvent.Invoke();
            }
            
            OnClientDisconnected();
        }
        
        protected virtual void OnClientDisconnected()
        {
            
        }

        private void InvokeClientAuthenticated()
        {
            if (onClientAuthenticatedEvent != null)
            {
                onClientAuthenticatedEvent.Invoke();
            }

            OnClientAuthenticated();
        }

        protected virtual void OnClientAuthenticated()
        {
            
        }
        
        private void InvokeServerSceneChanged(string sceneName)
        {

            if (onServerSceneChangedEvent != null)
            {
                onServerSceneChangedEvent.Invoke(sceneName);
            }
            
            OnServerSceneChanged(sceneName);
        }

        protected virtual void OnServerSceneChanged(string sceneName)
        {
            
        }
        
        private void InvokeClientSceneChanged(string sceneName)
        {
            if (onClientSceneChangedEvent != null)
            {
                onClientSceneChangedEvent.Invoke(sceneName);
            }
            
            OnClientSceneChanged(sceneName);
        }

        protected virtual void OnClientSceneChanged(string sceneName)
        {
            
        }
#endregion

        public void Shutdown()
        {
            if (networkManagerMode == NetworkManagerMode.None)
            {
                return;
            }
            
            switch (networkManagerMode)
            {
                case NetworkManagerMode.None:
                    break;
                case NetworkManagerMode.Host:
                    StopHost();
                    break;
                case NetworkManagerMode.Server:
                    StopServer();
                    break;
                case NetworkManagerMode.Client:
                    StopClient();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        private void ShutdownInternal()
        {
            InvokeShutdownEvent();
            this.UnregisterAllNetworkUpdates();

            if (hasAuthenticator)
            {
                networkConfig.authenticator.Shutdown();
            }
            
            connectionManager.Shutdown();
            connectionManager.connectionData = ConnectionData.Parse(networkConfig.ip, networkConfig.port);

            if (customMessageManager != null)
            {
                customMessageManager.Shutdown();
                customMessageManager = null;
            }
            
            if (messageManager != null)
            {
                messageManager.Shutdown();
                messageManager = null;
            }

            if (spawnManager != null)
            {
                spawnManager.Shutdown();
                spawnManager = null;
            }

            if (sceneManager != null)
            {
                sceneManager.Shutdown();
                sceneManager = null;
            }

            if (prefabHandler != null)
            {
                prefabHandler.Shutdown();
                prefabHandler = null;
            }

            if (behaviourUpdater != null)
            {
                behaviourUpdater.Shutdown();
                behaviourUpdater = null;
            }
            
            if (timeSystem != null)
            {
                timeSystem.Shutdown();
                timeSystem = null;
            }
            
            realTimeProvider = null;

            networkManagerMode = NetworkManagerMode.None;
            BufferPool.Clear();
            
#if UNITY_EDITOR || NETCODE_DEBUG
            NetworkDebug.ClearValues();
#endif
        }

        private void OnDestroy()
        {
            Shutdown();
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder stringBuilder)
        {
            if (!isServer && !isClient)
            {
                return;
            }

            if (isServer)
            {
                networkServer.ToString(stringBuilder);
                stringBuilder.AppendLine();
            }

            if (isClient)
            {
                networkClient.ToString(stringBuilder);
                stringBuilder.AppendLine();
            }
            
            timeSystem.ToString(stringBuilder);
        }
#endif
    }
}