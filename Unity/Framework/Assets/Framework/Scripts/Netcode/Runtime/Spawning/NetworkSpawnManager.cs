using System;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;
using Cache = Framework.Pool.Cache;
using Object = UnityEngine.Object;

namespace Framework.Netcode
{
    public class NetworkSpawnManager
    {
        private NetworkManager networkManager;
        private NetworkPrefabManager prefabManager;
        private NetworkPrefabHandler prefabHandler;
        private readonly Dictionary<uint, NetworkObject> spawnedNetworkObjectMap = new Dictionary<uint, NetworkObject>();
        internal readonly HashSet<NetworkObject> spawnedNetworkObjectList = new HashSet<NetworkObject>();
        private readonly Dictionary<uint, NetworkObject> spawnableSceneNetworkObjects = new Dictionary<uint, NetworkObject>();
        
        private uint networkObjectIdGenerator = 1;

        internal void Initialize(NetworkManager networkManager)
        {
            this.networkManager = networkManager;
            prefabHandler = networkManager.prefabHandler;
            
            prefabManager = new NetworkPrefabManager();
            prefabManager.Initialize(networkManager);
        }

        private uint GetNewNetworkObjectId()
        {
            var id = networkObjectIdGenerator;
            networkObjectIdGenerator += 1;
            return id;
        }

        internal bool SpawnNetworkObject(NetworkObject networkObject)
        {
            var networkId = GetNewNetworkObjectId();
            return SpawnNetworkObjectInternal(networkObject, networkId);
        }

        internal bool SpawnNetworkObject(NetworkObject networkObject, uint networkObjectId)
        {
            return SpawnNetworkObjectInternal(networkObject, networkObjectId);
        }
        
        public bool FindSpawnedNetworkObject(uint networkId, out NetworkObject networkObject)
        {
            return spawnedNetworkObjectMap.TryGetValue(networkId, out networkObject);
        }

        public NetworkObject FindSceneNetworkObject(uint sceneId)
        {
            NetworkObject networkObject = null;
            if (sceneId == 0)
            {
                Log.Error("can't find scene NetworkObject for 0 sceneId");
            }
            else if (spawnableSceneNetworkObjects.TryGetValue(sceneId, out networkObject))
            {
                spawnableSceneNetworkObjects.Remove(sceneId);
            }
            else
            {
                Log.ErrorFormat("Failed to find scene NetworkObject. [{0}={1}]", nameof(NetworkObject.sceneId), sceneId);
            }
            
            return networkObject;
        }

        public NetworkObject CreateNetworkObject(uint assetId)
        {
            NetworkObject networkObject;
            if (prefabHandler.HandleInstantiate(assetId, Vector3.zero, Quaternion.identity, out networkObject))
            {
                
            }
            else if (prefabManager.TryGetPrefab(assetId, out var prefab))
            {
                networkObject = Object.Instantiate(prefab);
            }
            else
            {
                Log.ErrorFormat("Failed to create object. [{0}={1}]. prefab could not be found. Is the prefab registered with {2}?", nameof(NetworkObject.assetId), assetId, nameof(NetworkManager));
            }
            
            return networkObject;
        }

        //server & client side
        private bool SpawnNetworkObjectInternal(NetworkObject networkObject, uint networkId)
        {
#if UNITY_EDITOR
            if (UnityEditor.PrefabUtility.IsPartOfPrefabAsset(networkObject))
            {
                throw new Exception("NetworkObject is a prefab asset, it can't spawn");
            }
#endif
            
            if (networkObject == null)
            {
                throw new ArgumentNullException(nameof(networkObject), "Cannot spawn null object");
            }

            if (networkObject.isSpawned)
            {
                throw new Exception("Object is already spawned");
            }
            
            if (spawnedNetworkObjectMap.ContainsKey(networkId))
            {
                Log.WarningFormat("Trying to spawn {0} {1} that already exists!", nameof(NetworkObject.networkObjectId), networkId);
                return false;
            }

            networkObject.isSpawned = true;
            networkObject.networkObjectId = networkId;
            networkObject.networkManager = networkManager;
            networkObject.OnSpawn();
            spawnedNetworkObjectMap.Add(networkId, networkObject);
            spawnedNetworkObjectList.Add(networkObject);
            
            return true;
        }

        internal void DespawnNetworkObject(NetworkObject networkObject)
        {
            if (!networkObject.isSpawned)
            {
                throw new Exception("Object is not spawned");
            }

            var networkObjectId = networkObject.networkObjectId;
            if (!spawnedNetworkObjectMap.ContainsKey(networkObjectId))
            {
                Log.Warning("Trying to despawn object but it doesn't seem to exist anymore!");
                return;
            }

            networkObject.OnDespawn();
            networkObject.networkObjectId = 0;
            networkObject.isSpawned = false;
            spawnedNetworkObjectMap.Remove(networkObjectId);
            spawnedNetworkObjectList.Remove(networkObject);
        }
        
        internal void SendSpawnMessageTo(NetworkObject networkObject, NetworkConnectionToClient connection)
        {
            if (networkObject.serverOnly)
            {
                return;
            }
            
            var sceneObject = new SceneObject();
            networkObject.GetMessageSceneObject(ref sceneObject, connection);

            using var pooled = BufferPool.GetWriter();
            var writer = pooled.writer;

            if (!connection.isLocalConnection)
            {
                networkObject.SynchronizeNetworkBehaviours(writer, connection);
                sceneObject.payload = Cache.ToArray(writer);
            }

            var message = new CreateObjetMessage();
            message.sceneObject = sceneObject;
            
            connection.Send(message);
        }

        internal void SendDespawnMessageTo(NetworkObject networkObject, NetworkConnectionToClient connection)
        {
            if (networkObject.serverOnly)
            {
                return;
            }

            var message = new DestroyObjectMessage();
            message.networkObjectId = networkObject.networkObjectId;
            connection.Send(message);
        }

        internal void ServerDespawnAllNetworkObjects()
        {
            var networkObjects = new HashSet<NetworkObject>(spawnedNetworkObjectList);
            foreach (var networkObject in networkObjects)
            {
                if (networkObject != null)
                {
                    networkManager.networkServer.DespawnNetworkObject(networkObject);
                }
            }
            
            spawnedNetworkObjectMap.Clear();
            spawnedNetworkObjectList.Clear();
        }

        internal void ClientDespawnAllNetworkObjects()
        {
            var networkObjects = new HashSet<NetworkObject>(spawnedNetworkObjectList);
            foreach (var networkObject in networkObjects)
            {
                if (networkObject != null)
                {
                    networkManager.networkClient.DespawnNetworkObject(networkObject);
                }
            }
            
            spawnedNetworkObjectMap.Clear();
            spawnedNetworkObjectList.Clear();
        }

        internal void PrepareToSpawnSceneObjects()
        {
            var networkObjects = Object.FindObjectsOfType<NetworkObject>();
            foreach (var networkObject in networkObjects)
            {
                if (networkObject.isSpawned || !networkObject.isSceneObject || !networkObject.gameObject.activeInHierarchy)
                {
                    continue;
                }

                if (networkObject.serverOnly)
                {
                    networkObject.gameObject.SetActive(false);
                    continue;
                }

                AddSpawnableSceneNetworkObject(networkObject);
            }
        }
        
        internal void DestroyNetworkObject(NetworkObject networkObject)
        {
            if (networkObject.isSceneObject)
            {
                AddSpawnableSceneNetworkObject(networkObject);
            }
            else if (!prefabHandler.HandleDestroy(networkObject))
            {
                Object.Destroy(networkObject.gameObject);
            }
        }

        private void AddSpawnableSceneNetworkObject(NetworkObject networkObject)
        {
            //Log.Error("add scene object:{0}", networkObject.sceneId);
            var sceneId = networkObject.sceneId;
            if (!spawnableSceneNetworkObjects.ContainsKey(sceneId))
            {
                spawnableSceneNetworkObjects.Add(sceneId, networkObject);
            }
            else
            {
                Log.ErrorFormat("already exist NetworkObject with sceneId:{0}", sceneId);
            }
        }

        internal void Shutdown()
        {
            prefabManager.Shutdown();
            
            //Log.Error("{0}:{1}", nameof(NetworkSpawnManager), spawnedNetworkObjectList.Count);
            foreach (var networkObject in spawnedNetworkObjectList)
            {
                if (networkObject != null)
                {
                    Object.Destroy(networkObject.gameObject);
                }
            }
            
            spawnedNetworkObjectMap.Clear();
            spawnedNetworkObjectList.Clear();
        }
    }
}