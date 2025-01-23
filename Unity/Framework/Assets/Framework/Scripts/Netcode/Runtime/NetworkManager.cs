using System;
using System.Collections.Generic;
using System.Net;
using Framework.Logger;
using UnityEngine;
using Framework.Core.Game;

namespace Framework.Netcode
{
    public class NetworkManager : MonoBehaviour, INetworkUpdateSystem
    {
        [SerializeField]
        public NetworkConfig networkConfig = new NetworkConfig() { tickRate = 30, ip = "127.0.0.1", port = 44444 };
        
        public readonly NetworkConnectionManager connectionManager = new NetworkConnectionManager();
        public NetworkTimeSystem timeSystem { get; private set; }
        public IRealTimeProvider realTimeProvider { get; private set; }
        public NetworkMessageManager messageManager { get; private set; }
        public NetworkSpawnManager spawnManager { get; private set; }
        public bool shuttingDown { get; private set; }
        
        private static NetworkManager instance;

        public static NetworkManager Instance
        {
            get
            {
                return instance;
            }
        }
        
        /// <summary>
        /// This callback is invoked when the local server is started and listening for incoming connections.
        /// </summary>
        public event Action onServerStarted;

        /// <summary>
        /// The callback to invoke once the local client is ready
        /// </summary>
        public event Action onClientStarted;
        
        public const int ServerClientId = 0;
        


        public bool isServer
        {
            get
            {
                return connectionManager.localClient.isServer;
            }
        }
        
        public bool isClient
        {
            get
            {
                return connectionManager.localClient.isClient;
            }
        }

        public bool isHost
        {
            get
            {
                return connectionManager.localClient.isHost;
            }
        }

        public bool serverIsHost
        {
            get
            {
                return connectionManager.connectedClientIds.Contains(ServerClientId);
            }
        }

        public NetworkClient localClient
        {
            get
            {
                return connectionManager.localClient;
            }
        }

        public bool isListening
        {
            get
            {
                return connectionManager.isListening;
            }
            set
            {
                connectionManager.isListening = value;
            }
        }

        public IReadOnlyDictionary<uint, NetworkClient> connectedClients
        {
            get
            {
                if (!isServer)
                {
                    throw new Exception($"{nameof(connectionManager.networkClients)} should only be accessed on server.");
                }
                
                return connectionManager.networkClients;
            }
        }

        public IReadOnlyList<uint> connectedClientIds
        {
            get
            {
                return connectionManager.connectedClientIds;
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
                    return timeSystem.tickSystem.serverTime;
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
        
        private enum StartType
        {
            Server,
            Host,
            Client
        }
        
        internal enum ServerShutdownStates
        {
            None,
            WaitForClientDisconnects,
            InternalShutdown,
            ShuttingDown,
        };

        private ServerShutdownStates serverShutdownState;
        private float shutdownTimeout;
        
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                Init();
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        protected virtual void Init()
        {
            connectionManager.connectionData = new ConnectionData(IPAddress.Parse(networkConfig.ip), networkConfig.port);
        }
        
        private void Initialize(bool server)
        {
            if (server)
            {
                serverShutdownState = ServerShutdownStates.None;
            }

            realTimeProvider = new RealTimeProvider();
            this.RegisterNetworkUpdate(NetworkUpdateStage.EarlyUpdate);
            this.RegisterNetworkUpdate(NetworkUpdateStage.PreUpdate);
            this.RegisterNetworkUpdate(NetworkUpdateStage.PostLateUpdate);
            
            connectionManager.Initialize(this, NetworkProtocol.Tcp);
            
            var messageSender = new DefaultNetworkMessageSender(connectionManager);
            messageManager = new NetworkMessageManager( messageSender);
            messageManager.Initialize(this);
            messageManager.OnClientConnect(ServerClientId);

            spawnManager = new NetworkSpawnManager();
            spawnManager.Initialize(this);
            
            timeSystem = isServer ? NetworkTimeSystem.ServerTimeSystem() : NetworkTimeSystem.ClientTimeSystem();
            timeSystem.Initialize(this);
        }

        private bool CanStartAs(StartType type)
        {
            if (connectionManager.isListening)
            {
                Log.Warning("Cannot start {0} while an instance is already running", type.ToString());
                return false;
            }

            return true;
        }

        public bool StartServer(string ip, int port)
        {
            connectionManager.connectionData = new ConnectionData(IPAddress.Parse(ip), port);
            return StartServer();
        }
        
        public bool StartServer()
        {
            if (!CanStartAs(StartType.Server))
            {
                return false;
            }

            connectionManager.localClient.SetRole(true, false);
            connectionManager.localClient.clientId = ServerClientId;
            Initialize(true);
            
            try
            {
                isListening = connectionManager.StartServer();
                if (isListening)
                {
                    spawnManager.ServerSpawnSceneObjectsOnStartSweep();
                    onServerStarted?.Invoke();
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
                connectionManager.localClient.SetRole(false, false);
                isListening = false;
            }

            return isListening;
        }

        public bool StartHost(string ip, int port)
        {
            connectionManager.connectionData = new ConnectionData(IPAddress.Parse(ip), port);
            return StartHost();
        }

        public bool StartHost()
        {
            if (!CanStartAs(StartType.Host))
            {
                return false;
            }

            connectionManager.localClient.SetRole(true, true);
            Initialize(true);
            
            try
            {
                isListening = connectionManager.StartServer();
                if (isListening)
                {
                    HostServerInitialize();
                    spawnManager.ServerSpawnSceneObjectsOnStartSweep();
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
                connectionManager.localClient.SetRole(false, false);
                isListening = false;
            }

            return isListening;
        }

        private void HostServerInitialize()
        {
            connectionManager.HandleConnectionRequest(ServerClientId);
            onServerStarted?.Invoke();
            onClientStarted?.Invoke();
        }

        public bool StartClient(string ip, int port)
        {
            connectionManager.connectionData = new ConnectionData(IPAddress.Parse(ip), port);
            return StartClient();
        }

        public bool StartClient()
        {
            if (!CanStartAs(StartType.Client))
            {
                return false;
            }
            
            connectionManager.localClient.SetRole(false, true);
            Initialize(true);
            
            try
            {
                isListening = connectionManager.StartClient();
                if (isListening)
                {
                    onClientStarted?.Invoke();
                }
            }
            catch (Exception e)
            {
                Log.Exception(e);
                connectionManager.localClient.SetRole(false, false);
                isListening = false;
            }

            return isListening;
        }

        public void NetworkUpdate(NetworkUpdateStage updateStage)
        {
            switch (updateStage)
            {
                case NetworkUpdateStage.EarlyUpdate:
                    messageManager.ProcessReceiveMessageQueue();
                    break;
                case NetworkUpdateStage.PreUpdate:
                    timeSystem.Update();
                    break;
                case NetworkUpdateStage.PostLateUpdate:
                    connectionManager.Update();
                    messageManager.ProcessSendMessageQueue();
                    if (shuttingDown)
                    {
                        if (isServer)
                        {
                            ProcessServerShutdown();
                        }
                        else
                        {
                            ShutdownInternal();
                        }
                    }
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(updateStage), updateStage, null);
            }
        }

        public void DisconnectClient(uint clientId, string reason = null)
        {
            connectionManager.DisconnectClient(clientId, reason);
        }

        public virtual void Shutdown()
        {
            if (shuttingDown)
            {
                return;
            }
            
            if (isServer || isClient)
            {
                shuttingDown = true;
            }
        }
        
        private void ProcessServerShutdown()
        {
            var minClientCount = isHost ? 2 : 1;
            switch (serverShutdownState)
            {
                case ServerShutdownStates.None:
                    if (connectedClients.Count >= minClientCount)
                    {
                        var hostServer = isHost ? "host" : "server";
                        var disconnectReason = $"Disconnected due to {hostServer} shutting down.";

                        var clientIds = connectedClientIds;
                        for (var i = clientIds.Count - 1; i >= 0; i--)
                        {
                            var clientId = clientIds[i];
                            if (clientId == ServerClientId)
                            {
                                continue;
                            }

                            connectionManager.DisconnectClient(clientId, disconnectReason);
                        }

                        serverShutdownState = ServerShutdownStates.WaitForClientDisconnects;
                        shutdownTimeout = realTimeProvider.realTimeSinceStartup + 5;
                    }
                    else
                    {
                        serverShutdownState = ServerShutdownStates.InternalShutdown;
                        ProcessServerShutdown();
                    }
                    break;
                case ServerShutdownStates.WaitForClientDisconnects:
                    if (connectionManager.connectedClientIds.Count < minClientCount || shutdownTimeout < realTimeProvider.realTimeSinceStartup)
                    {
                        serverShutdownState = ServerShutdownStates.InternalShutdown;
                        ProcessServerShutdown();
                    }
                    break;
                case ServerShutdownStates.InternalShutdown:
                    serverShutdownState = ServerShutdownStates.ShuttingDown;
                    ShutdownInternal();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool ClientIsConnected(uint clientId)
        {
            if (connectionManager.networkClients.TryGetValue(clientId, out var client))
            {
                return client.isConnected;
            }

            return false;
        }
        
        private void ShutdownInternal()
        {
            this.UnregisterAllNetworkUpdates();
            connectionManager.Shutdown();
            connectionManager.connectionData = new ConnectionData(IPAddress.Parse(networkConfig.ip), networkConfig.port);

            if (timeSystem != null)
            {
                timeSystem.Shutdown();
                timeSystem = null;
            }
            
            realTimeProvider = null;

            if (messageManager != null)
            {
                messageManager.Shutdown();
                messageManager = null;
            }

            shuttingDown = false;
        }
        
        protected virtual void Dispose()
        {
            ShutdownInternal();
        }

        private void OnDestroy()
        {
            Dispose();
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder stringBuilder)
        {
            if (!isServer && !isClient)
            {
                return;
            }

            connectionManager.ToString(stringBuilder);
            stringBuilder.AppendLine();
            timeSystem.ToString(stringBuilder);
        }
#endif
    }
}