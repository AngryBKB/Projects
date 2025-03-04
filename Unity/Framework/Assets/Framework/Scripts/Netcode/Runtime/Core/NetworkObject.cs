using System;
using System.Collections.Generic;
using UnityEngine;
using Framework.Hash;
using Framework.Logger;
using Framework.Serialization;
using Cache = Framework.Pool.Cache;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Framework.Netcode
{
    public sealed class NetworkObject : MonoBehaviour
    {
        [SerializeField]
        internal bool serverOnly;
        
        [SerializeField]
        internal uint assetId;
        
        [SerializeField]
        internal uint sceneId;
        
        [SerializeField]
        public bool synchronizeTransform = true;

        public NetworkManager networkManager { get; internal set; }

        public uint networkObjectId { get; internal set; }

        internal NetworkConnectionToClient ownerClient;

        public NetworkConnectionToClient ownerConnection
        {
            get
            {
                if (!isServer)
                {
                    throw new Exception("ownerConnection is only can be called form server");
                }

                return ownerClient;
            }
            set
            {
                if (!isServer)
                {
                    throw new Exception("ownerConnection is only can be called form server");
                }

                if (ownerClient == value)
                {
                    return;
                }

                if (ownerClient != null)
                {
                    ownerClient.RemoveOwnedNetworkObject(this);
                }

                ownerClient = value;

                if (ownerClient != null)
                {
                    ownerClient.AddOwnedNetworkObject(this);
                }
            }
        }

        public bool hasOwnerConnection
        {
            get
            {
                if (!isServer)
                {
                    throw new Exception("hasOwnerConnection is only can be called form server");
                }

                return ownerClient != null;
            }
        }

        public bool isSpawned { get; internal set; }
        
        public bool isServer { get; internal set; }
        
        public bool isClient { get; internal set; }
        
        public bool isOwned { get; internal set; }
        
        public bool isPlayerObject { get; internal set; }
        
        public bool isSceneObject
        {
            get { return sceneId != 0; }
        }
        
        public bool isLocalPlayer { get; internal set; }

        public bool isOwnerPlayerObject
        {
            get
            {
                if (!isServer)
                {
                    throw new Exception("not server");
                }

                return isPlayerObject && ownerClient != null && ownerClient.playerObject == this;
            }
        }

        internal readonly Dictionary<int, NetworkConnectionToClient> observers = new Dictionary<int, NetworkConnectionToClient>();

        internal bool hasObserver
        {
            get
            {
                return observers.Count > 0;
            }
        }
        
        private readonly List<NetworkBehaviour> networkBehaviours = new List<NetworkBehaviour>();

        public delegate bool VisibilityDelegate(NetworkObject networkObject, NetworkConnectionToClient connection);

        public VisibilityDelegate visibilityDelegate = null;
        
        private void Awake()
        {
            InitializeNetworkBehaviours();
        }

        private void InitializeNetworkBehaviours()
        {
            var childNetworkBehaviours = GetComponentsInChildren<NetworkBehaviour>(true);
            var count = childNetworkBehaviours.Length;
            networkBehaviours.Capacity = count;
            
            for (var i = 0; i < count; i++)
            {
                var networkBehaviour = childNetworkBehaviours[i];
                networkBehaviour.owner = this;
                networkBehaviour.behaviourId = (byte)i;
                networkBehaviour.Initialize();

                networkBehaviours.Add(networkBehaviour);
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            DisallowChildNetworkIdentities();
            SetupIds();
        }
        
        private void DisallowChildNetworkIdentities()
        {
            var networkObjects = GetComponentsInChildren<NetworkObject>(true);
            if (networkObjects.Length > 1)
            {
                // always log the next child component so it's easy to fix.
                // if there are multiple, then after removing it'll log the next.
                Log.Error($"'{name}' has another NetworkObject component on '{networkObjects[1].name}'. There should only be one NetworkObject, and it must be on the root object. Please remove the other one.", this);
            }
        }

        private void SetupIds()
        {
            var go = gameObject;
            if (PrefabUtility.IsPartOfPrefabAsset(go))
            {
                sceneId = 0;
                AssignAssetId(go);
            }
            else if (PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                var stage = PrefabStageUtility.GetPrefabStage(go);
                if (stage != null && !string.IsNullOrEmpty(stage.assetPath))
                {
                    sceneId = 0;
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(stage.assetPath);
                    AssignAssetId(prefab);
                }
            }
            else if (IsSceneObjectWithPrefabParent(go, out var prefab))
            {
                AssignSceneId(go);
                AssignAssetId(prefab);
            }
            else
            {
                AssignSceneId(go);
                if (!EditorApplication.isPlaying)
                {
                    assetId = 0;
                }
            }
        }

        private static bool IsSceneObjectWithPrefabParent(GameObject gameObject, out GameObject prefab)
        {
            prefab = null;
            if (PrefabUtility.IsPartOfPrefabInstance(gameObject))
            {
                prefab = PrefabUtility.GetCorrespondingObjectFromSource(gameObject);
                return prefab != null;
            }
            
            return false;
        }

        private void AssignAssetId(GameObject go)
        {
            var oldId = assetId;
            assetId = GetGlobalHash(go);
            if (assetId != oldId)
            {
                Undo.RecordObject(this, nameof(AssignAssetId));
            }
        }

        private void AssignSceneId(GameObject go)
        {
            if (EditorApplication.isPlaying)
            {
                return;
            }
            
            if (sceneId == 0 && BuildPipeline.isBuildingPlayer)
            {
                throw new InvalidOperationException($"Scene {gameObject.scene.path} needs to be opened and resaved before building, because the scene object {name} has no valid sceneId yet.");
            }

            var oldId = sceneId;
            sceneId = GetGlobalHash(go);
            if (sceneId != oldId)
            {
                Undo.RecordObject(this, nameof(AssignSceneId));
            }
        }

        private static uint GetGlobalHash(GameObject go)
        {
            var globalId = GlobalObjectId.GetGlobalObjectIdSlow(go);
            return XXHash.ToUint32(globalId.ToString());
        }
#endif // UNITY_EDITOR

        internal void GetMessageSceneObject(ref SceneObject sceneObject, NetworkConnectionToClient targetConnection)
        {
            sceneObject.assetId = assetId;
            sceneObject.sceneId = sceneId;
            sceneObject.networkObjectId = networkObjectId;
            sceneObject.isPlayerObject = isPlayerObject;
            sceneObject.isLocalPlayer = targetConnection.playerObject == this;
            sceneObject.isOwned = ownerClient == targetConnection;
            sceneObject.hasTransform = synchronizeTransform;
            if (sceneObject.hasTransform)
            {
                var data = new SceneObject.TransformData();

                var tran = transform;
                data.position = tran.position;
                data.rotation = tran.rotation;
                data.scale = tran.localScale;

                sceneObject.transform = data;
            }
        }

        internal void SynchronizeNetworkBehaviours(BufferWriter writer, NetworkConnectionToClient targetConnection)
        {
            var count = networkBehaviours.Count;
            if (count == 0)
            {
                return;
            }

            var position = writer.position;
            
            var writeCount = 0;
            writer.Write(writeCount);
            
            for (var i = 0; i < count; i++)
            {
                var networkBehaviour = networkBehaviours[i];
                if (networkBehaviour.SynchronizeNetworkBehaviour(writer, targetConnection))
                {
                    writeCount += 1;
                }
            }

            var endPosition = writer.position;
            writer.Seek(position);
            writer.Write(writeCount);
            writer.Seek(endPosition);
        }

        internal void SynchronizeNetworkBehaviours(BufferReader reader)
        {
            var count = networkBehaviours.Count;
            if (count == 0)
            {
                return;
            }

            reader.Read(out count);
            for (var i = 0; i < count; i++)
            {
                reader.Read(out byte behaviourId);
                var networkBehaviour = networkBehaviours[behaviourId];
                networkBehaviour.SynchronizeNetworkBehaviour(reader);
            }
        }

        internal void PreUpdateNetworkVariablesToObservers()
        {
            
        }

        internal void UpdateNetworkVariablesToObservers()
        {
            var count = networkBehaviours.Count;
            if (count == 0)
            {
                return;
            }
            
            using var pooled = BufferPool.GetWriter();
            var writer = pooled.writer;

            foreach (var connection in observers.Values)
            {
                if (connection.isLocalConnection)
                {
                    continue;
                }

                writer.Truncate(0);
                
                // var writeCount = 0;
                // writer.Write(writeCount);
                //
                // for (var i = 0; i < count; i++)
                // {
                //     var networkBehaviour = networkBehaviours[i];
                //     if (networkBehaviour.UpdateNetworkVariableTo(writer, connection))
                //     {
                //         writeCount += 1;
                //     }
                // }
                //
                // if (writeCount == 0)
                // {
                //     continue;
                // }
                //
                // writer.Seek(0);
                // writer.Write(writeCount);

                if (ApplyNetworkVariablesTo(writer, connection))
                {
                    var message = new VariableUpdateMessage();
                    message.networkObjectId = networkObjectId;
                    message.payload = Cache.ToArray(writer);
                    connection.Send(message);
                }
            }
        }

        internal void UpdateNetworkVariablesToServer()
        {
            var count = networkBehaviours.Count;
            if (count == 0)
            {
                return;
            }
            
            using var pooled = BufferPool.GetWriter();
            var writer = pooled.writer;
            
            // var writeCount = 0;
            // writer.Write(writeCount);
            //     
            // for (var i = 0; i < count; i++)
            // {
            //     var networkBehaviour = networkBehaviours[i];
            //     if (networkBehaviour.UpdateNetworkVariableTo(writer))
            //     {
            //         writeCount += 1;
            //     }
            // }
            //
            // if (writeCount == 0)
            // {
            //     return;
            // }
            //     
            // writer.Seek(0);
            // writer.Write(writeCount);

            if (ApplyNetworkVariablesTo(writer))
            {
                var message = new VariableUpdateMessage();
                message.networkObjectId = networkObjectId;
                message.payload = Cache.ToArray(writer);
                networkManager.networkClient.Send(message);
            }
        }

        private bool ApplyNetworkVariablesTo(BufferWriter writer, NetworkConnectionToClient targetConnection = null)
        {
            var position = writer.position;
            
            var writeCount = 0;
            writer.Write(writeCount);
            
            var count = networkBehaviours.Count;
            for (var i = 0; i < count; i++)
            {
                var networkBehaviour = networkBehaviours[i];
                if (networkBehaviour.UpdateNetworkVariablesTo(writer, targetConnection))
                {
                    writeCount += 1;
                }
            }

            if (writeCount == 0)
            {
                writer.Truncate(position);
                return false;
            }

            var endPosition = writer.position;
            writer.Seek(position);
            writer.Write(writeCount);
            writer.Seek(endPosition);
            return true;
        }

        internal void UpdateNetworkVariables(BufferReader reader, bool markDirty)
        {
            var count = networkBehaviours.Count;
            if (count == 0)
            {
                return;
            }
            
            reader.Read(out count);
            for (var i = 0; i < count; i++)
            {
                reader.Read(out byte behaviourId);
                var networkBehaviour = networkBehaviours[behaviourId];
                networkBehaviour.UpdateNetworkVariables(reader, markDirty);
            }
        }

        internal void PostUpdateNetworkVariablesToObservers()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                networkBehaviour.ResetNetworkBehaviourDirty();
            }
        }

        internal void SetOwnerConnection(NetworkConnectionToClient connection)
        {
            if (ownerClient != null && ownerClient != connection)
            {
                Log.ErrorFormat("Object {0} networkObjectId={1} already has an owner. Use RemoveClientAuthority() first", this, networkObjectId);
                return;
            }
            
            ownerConnection = connection;
        }

        internal void AddObserver(NetworkConnectionToClient connection)
        {
            if (observers.ContainsKey(connection.channelId))
            {
                return;
            }

            observers.Add(connection.channelId, connection);
            connection.AddToObserving(this);
        }

        internal void RemoveObserver(NetworkConnectionToClient connection)
        {
            if (observers.ContainsKey(connection.channelId))
            {
                observers.Remove(connection.channelId);
                connection.RemoveFromObserving(this);
            }
        }

        internal void ClearObserver(bool sendMessage = true)
        {
            foreach (var observer in observers.Values)
            {
                observer.RemoveFromObserving(this, sendMessage);
            }
            
            observers.Clear();
        }

        public void AssignClientAuthority(NetworkConnectionToClient connection)
        {
            if (!isServer)
            {
                throw new Exception("only server can assign authority");
            }

            if (connection == null)
            {
                throw new Exception("connection cannot be null. Use RemoveClientAuthority() instead.");
            }

            if (ownerClient != null)
            {
                if (ownerClient == connection)
                {
                    return;
                }
                
                throw new Exception("object already has an owner. Use RemoveClientAuthority() first");
            }

            ownerConnection = connection;
            networkManager.networkServer.OnNetworkObjectAuthorityChange(this, connection);
        }
        
        public void RemoveClientAuthority()
        {
            if (!isServer)
            {
                throw new Exception("only server can remove authority");
            }

            if (ownerClient != null)
            {
                if (ownerClient.playerObject == this)
                {
                    Log.Error("cannot remove authority for a player object");
                    return;
                }

                var previousOwner = ownerClient;
                ownerConnection = null;
                networkManager.networkServer.OnNetworkObjectAuthorityChange(this, previousOwner);
            }
        }

        public void Despawn()
        {
            networkManager.Despawn(this);
        }

        public bool TryGetNetworkBehaviour(byte behaviourId, out NetworkBehaviour networkBehaviour)
        {
            if (behaviourId < networkBehaviours.Count)
            {
                networkBehaviour = networkBehaviours[behaviourId];
                return true;
            }

            networkBehaviour = null;
            return false;
        }

        public bool TryGetNetworkBehaviour<T>(byte behaviourId, out T t) where T : NetworkBehaviour
        {
            if (behaviourId < networkBehaviours.Count)
            {
                var networkBehaviour = networkBehaviours[behaviourId];
                t = networkBehaviour as T;
                return t != null;
            }

            t = null;
            return false;
        }

        internal bool CheckVisibility(NetworkConnectionToClient connection)
        {
            if (visibilityDelegate == null || visibilityDelegate(this, connection))
            {
                return true;
            }

            return false;
        }
        
        internal void OnSpawn()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnSpawn();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }

        internal void OnDespawn()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnDespawn();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStartHost()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStartHost();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }

        internal void OnStopHost()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStopHost();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStartServer()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStartServer();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStopServer()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStopServer();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStartClient()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStartClient();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStopClient()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStopClient();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStartLocalPlayer()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStartLocalPlayer();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStopLocalPlayer()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStopLocalPlayer();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        private bool hadAuthority;
        internal void NotifyAuthority()
        {
            if (!hadAuthority && isOwned)
            {
                OnStartAuthority();
            }
            else if (hadAuthority && !isOwned)
            {
                OnStopAuthority();
            }
            
            hadAuthority = isOwned;
        }

        private void OnStartAuthority()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStartAuthority();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }
        
        internal void OnStopAuthority()
        {
            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.OnStopAuthority();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }

        internal void Clear()
        {
            isSpawned = false;
            isServer = false;
            isClient = false;
            isOwned = false;
            hadAuthority = false;
            isPlayerObject = false;
            isLocalPlayer = false;
            ownerClient = null;
            networkObjectId = 0;
            observers.Clear();

            foreach (var networkBehaviour in networkBehaviours)
            {
                try
                {
                    networkBehaviour.Clear();
                }
                catch (Exception e)
                {
                    Log.Exception(e, networkBehaviour);
                }
            }
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder stringBuilder)
        {
            stringBuilder.AppendFormat("isSpawned:{0}", isSpawned);
            if (isSpawned)
            {
                stringBuilder.AppendFormat("\nnetworkObjectId:{0}", networkObjectId);
                stringBuilder.AppendFormat("\nisServer:{0}", isServer);
                stringBuilder.AppendFormat("\nisClient:{0}", isClient);
                stringBuilder.AppendFormat("\nisOwned:{0}", isOwned);
                stringBuilder.AppendFormat("\nisPlayerObject:{0}", isPlayerObject);
                stringBuilder.AppendFormat("\nisLocalPlayer:{0}", isLocalPlayer);

                if (isServer)
                {
                    stringBuilder.AppendFormat("\nownerConnection:{0}", ownerClient != null ? ownerClient.channelId : 0);
                }
            }
        }
#endif
    }
}