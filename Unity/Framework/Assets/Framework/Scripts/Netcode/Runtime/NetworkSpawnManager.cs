using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;
using Object = UnityEngine.Object;

namespace Framework.Netcode
{
    public class NetworkSpawnManager
    {
        private NetworkManager networkManager;
        private NetworkPrefabManager prefabManager;
        private readonly Dictionary<uint, NetworkObject> spawnedNetworkObjectMap = new Dictionary<uint, NetworkObject>();
        private readonly HashSet<NetworkObject> spawnedNetworkObjectList = new HashSet<NetworkObject>();
        
        private uint networkObjectIdGenerator = 1;

        public void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;

            prefabManager = new NetworkPrefabManager();
            prefabManager.Initialize(networkManager);
        }

        public uint GetNewNetworkObjectId()
        {
            var id = networkObjectIdGenerator;
            networkObjectIdGenerator += 1;
            return id;
        }

        internal void ServerSpawnSceneObjectsOnStartSweep()
        {
            var networkObjects = Object.FindObjectsOfType<NetworkObject>();
            if (networkObjects.Length == 0)
            {
                return;
            }
            
            var networkObjectsToSpawn = ListPool<NetworkObject>.Get();
            foreach (var networkObject in networkObjects)
            {
                if (networkObject.networkObjectType == NetworkObjectType.None)
                {
                    networkObjectsToSpawn.Add(networkObject);
                }
            }

            foreach (var networkObject in networkObjectsToSpawn)
            {
                SpawnNetworkObjectLocally(networkObject, GetNewNetworkObjectId(), NetworkObjectType.PlacedInScene, NetworkManager.ServerClientId);
            }
            
            ListPool<NetworkObject>.Release(networkObjectsToSpawn);
        }

        internal NetworkObject CreateLocalNetworkObject(NetworkObject.SceneObject sceneObject)
        {
            NetworkObject networkObject = null;
            var globalObjectIdHash = sceneObject.hash;
            if (prefabManager.TryGetPrefab(globalObjectIdHash, out var prefab))
            {
                var go = Object.Instantiate(prefab);
                networkObject = go.GetComponent<NetworkObject>();
                if (sceneObject.hasTransform)
                {
                    var tran = go.transform;
                    tran.position = sceneObject.transform.position;
                    tran.rotation = sceneObject.transform.rotation;
                    tran.localScale = sceneObject.transform.scale;
                }
            }
            else
            {
                Log.Error($"Failed to create object locally. [{nameof(NetworkObject.globalObjectIdHash)}={globalObjectIdHash}]. prefab could not be found. Is the prefab registered with {nameof(NetworkManager)}?");

            }

            return networkObject;
        }

        //server & client side
        internal void SpawnNetworkObjectLocally(NetworkObject networkObject, uint networkId, NetworkObjectType objectType, uint ownerClientId)
        {
            if (networkObject == null)
            {
                throw new ArgumentNullException(nameof(networkObject), "Cannot spawn null object");
            }

            if (networkObject.isSpawned)
            {
                throw new Exception("Object is already spawned");
            }
            
            SpawnNetworkObjectLocallyCommon(networkObject, networkId, objectType, ownerClientId);
        }

        private void SpawnNetworkObjectLocallyCommon(NetworkObject networkObject, uint networkId, NetworkObjectType objectType, uint ownerClientId)
        {
            if (spawnedNetworkObjectMap.ContainsKey(networkId))
            {
                Log.Warning($"Trying to spawn {nameof(NetworkObject.networkObjectId)} {networkId} that already exists!");
                return;
            }

            networkObject.isSpawned = true;
            networkObject.networkObjectId = networkId;
            networkObject.ownerClientId = ownerClientId;
            networkObject.networkObjectType = objectType;
            
            spawnedNetworkObjectMap.Add(networkId, networkObject);
            spawnedNetworkObjectList.Add(networkObject);
        }

        internal void DespawnNetworkObject(uint networkObjectId, bool destroyGameObject)
        {
            if (spawnedNetworkObjectMap.TryGetValue(networkObjectId, out var networkObject))
            {
                DespawnNetworkObjectInternal(networkObject, destroyGameObject);
            }
        }

        internal void DespawnNetworkObject(NetworkObject networkObject, bool destroyGameObject)
        {
            if (!networkObject.isSpawned)
            {
                throw new Exception("Object is not spawned");
            }

            if (!networkManager.isServer)
            {
                throw new Exception("Only server can despawn objects");
            }

            DespawnNetworkObjectInternal(networkObject, destroyGameObject);
        }

        private void DespawnNetworkObjectInternal(NetworkObject networkObject, bool destroyGameObject)
        {
            if (networkManager == null)
            {
                return;
            }

            if (networkObject == null)
            {
                Log.Warning("Cannot despawn null object!");
                return;
            }

            var networkObjectId = networkObject.networkObjectId;
            if (!spawnedNetworkObjectMap.ContainsKey(networkObjectId))
            {
                Log.Warning("Trying to despawn object but it doesn't seem to exist anymore!");
                return;
            }

            if (networkManager.isServer)
            {
                var clientIds = networkManager.connectedClientIds;
                if (clientIds.Count > 0)
                {
                    var message = new DestroyObjectMessage();
                    message.networkObjectId = networkObjectId;
                    message.destroyGameObject = destroyGameObject;
                    networkManager.connectionManager.SendMessage(message, clientIds);
                }
            }
            
            networkObject.isSpawned = false;
            spawnedNetworkObjectMap.Remove(networkObjectId);
            spawnedNetworkObjectList.Remove(networkObject);

            if (destroyGameObject)
            {
                Object.Destroy(networkObject.gameObject);
            }
        }

        internal void SendSpawnMessageTo(NetworkObject networkObject, uint client)
        {
            if (client == NetworkManager.ServerClientId)
            {
                return;
            }

            var message = new CreateObjetMessage();
            message.sceneObject = networkObject.GetMessageSceneObject(client);
            networkManager.connectionManager.SendMessage(message, client);
        }

        internal void SendSpawnMessageTo(NetworkObject networkObject, IReadOnlyList<uint> clients)
        {
            foreach (var client in clients)
            {
                SendSpawnMessageTo(networkObject, client);
            }
        }
    }
}