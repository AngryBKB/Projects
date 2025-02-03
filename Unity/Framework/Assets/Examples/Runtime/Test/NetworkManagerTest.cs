using System.Collections.Generic;
using Framework.Logger;
using Framework.Netcode;
using UnityEngine;

namespace Examples
{
    public class NetworkManagerTest : NetworkManager
    {
        public NetworkObject prefab;

        public List<NetworkObject> networkObjects = new List<NetworkObject>();

        private void Update()
        {
            if (isServer)
            {
                if (Input.GetKeyDown(KeyCode.Space) && isServer)
                {
                    //NetworkManager.Instance.DisconnectClient(1, "666");
                }
                else if (Input.GetKeyDown(KeyCode.A))
                {
                    var networkObject = spawnManager.CreateNetworkObject(2912260908);;
                    Spawn(networkObject, networkServer.localConnection);

                    networkObjects.Add(networkObject);
                }
                else if (Input.GetKeyDown(KeyCode.B))
                {
                    foreach (var networkObject in networkObjects)
                    {
                        networkObject.Despawn();
                    }
                
                    networkObjects.Clear();
                }
                else if (Input.GetKeyDown(KeyCode.C))
                {
                    networkServer.DespawnAllNetworkObjects();
                }
                else if (Input.GetKeyDown(KeyCode.D))
                {
                    LoadScene("New Scene", true);
                }
                else if (Input.GetKeyDown(KeyCode.M))
                {
                    spawnManager.CreateNetworkObject(3834327976);
                }
            }
            else if (isClient)
            {
                if (Input.GetKeyDown(KeyCode.A))
                {
                    var message = new ClientCreateObjectMessage();
                    message.assetId = 2912260908;
                    networkClient.Send(message);
                }
                else if (Input.GetKeyDown(KeyCode.M))
                {
                    spawnManager.CreateNetworkObject(3834327976);
                }
            }
        }
        
        protected override void OnStartHost()
        {
            Log.Debug(nameof(OnStartHost));
        }

        protected override void OnStopHost()
        {
            Log.Debug(nameof(OnStopHost));
        }

        protected override void OnStartServer()
        {
            Log.Debug(nameof(OnStartServer));
            
            messageManager.RegisterMessageHandler<ClientCreateObjectMessage>();
            var handlerTest = new NetworkPrefabInstanceHandlerTest(prefab);
            prefabHandler.RegisterHandler(prefab, handlerTest);
        }

        protected override void OnStopServer()
        {
            Log.Debug(nameof(OnStopServer));
        }
        
        protected override void OnServerConnected(NetworkConnectionToClient connection)
        {
            Log.DebugFormat("{0}:{1}", nameof(OnServerConnected), connection.channelId);
        }
        
        protected override void OnServerDisconnected(NetworkConnectionToClient connection)
        {
            Log.DebugFormat("{0}:{1}", nameof(OnServerDisconnected), connection.channelId);
        }
        
        protected override void OnStartClient()
        {
            Log.Debug(nameof(OnStartClient));
            if (!isServer)
            {
                messageManager.RegisterMessageHandler<ClientCreateObjectMessage>();
                var handlerTest = new NetworkPrefabInstanceHandlerTest(prefab);
                prefabHandler.RegisterHandler(prefab, handlerTest);
            }
        }
        
        protected override void OnStopClient()
        {
            Log.Debug(nameof(OnStopClient));
        }
        
        protected override void OnClientConnected()
        {
            Log.Debug(nameof(OnClientConnected));
        }
        
        protected override void OnClientDisconnected()
        {
            Log.Debug(nameof(OnClientDisconnected));
        }

        protected override void OnServerCreatePlayer(NetworkConnectionToClient connection)
        {
            Log.DebugFormat("{0}:{1}", nameof(OnServerCreatePlayer), connection.channelId);
        }

        protected override void OnClientCreatePlayer()
        {
            Log.Debug(nameof(OnClientCreatePlayer));
        }
    }
    
    public class NetworkPrefabInstanceHandlerTest : INetworkPrefabInstanceHandler
    {
        private readonly NetworkObject prefab;
        private readonly List<NetworkObject> networkObjects = new List<NetworkObject>();

        public NetworkPrefabInstanceHandlerTest(NetworkObject prefab)
        {
            this.prefab = prefab;
        }
        
        public NetworkObject Instantiate(Vector3 position, Quaternion rotation)
        {
            NetworkObject networkObject;
            
            var count = networkObjects.Count;
            if (count > 0)
            {
                var last = count - 1;
                networkObject = networkObjects[last];
                networkObjects.RemoveAt(last);

                networkObject.transform.SetPositionAndRotation(position, rotation);
            }
            else
            {
                networkObject = Object.Instantiate(prefab, position, rotation);
            }

            networkObject.gameObject.SetActive(true);
            return networkObject;
        }

        public void Destroy(NetworkObject networkObject)
        {
            networkObjects.Add(networkObject);
            networkObject.gameObject.SetActive(false);
        }

        public void Shutdown()
        {
            foreach (var networkObject in networkObjects)
            {
                if (networkObject != null)
                {
                    Object.Destroy(networkObject.gameObject);
                }
            }
            
            networkObjects.Clear();
        }
    }
}