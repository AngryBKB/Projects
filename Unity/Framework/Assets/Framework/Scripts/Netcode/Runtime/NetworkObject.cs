using System;
using UnityEngine;
using Framework.Hash;
using Framework.Serialization;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace Framework.Netcode
{
    public sealed class NetworkObject : MonoBehaviour
    {
        [SerializeField]
        internal uint globalObjectIdHash;
        
        [SerializeField]
        internal uint inScenePlacedSourceGlobalObjectIdHash;
        
        [SerializeField]
        public bool synchronizeTransform = true;

        public uint networkObjectId { get; internal set; }
        public uint ownerClientId { get; internal set; }

        public NetworkObjectType networkObjectType { get; internal set; } = NetworkObjectType.None;

        public bool IsSceneObject
        {
            get
            {
                return networkObjectType == NetworkObjectType.PlacedInScene;
            }
        }

        public NetworkManager networkManager
        {
            get
            {
                return NetworkManager.Instance;
            }
        }

        public bool isSpawned { get; internal set; }

#if UNITY_EDITOR
        private const string k_GlobalIdTemplate = "GlobalObjectId_V1-{0}-{1}-{2}-{3}";

        /// <summary>
        /// Object Types <see href="https://docs.unity3d.com/ScriptReference/GlobalObjectId.html"/>
        /// Parameter 0 of <see cref="k_GlobalIdTemplate"/>
        /// </summary>
        // 0 = Null (when considered a null object type we can ignore)
        // 1 = Imported Asset
        // 2 = Scene Object
        // 3 = Source Asset.
        private const int k_NullObjectType = 0;
        private const int k_ImportedAssetObjectType = 1;
        private const int k_SceneObjectType = 2;
        private const int k_SourceAssetObjectType = 3;

        private void OnValidate()
        {
            // do NOT regenerate GlobalObjectIdHash for NetworkPrefabs while Editor is in PlayMode
            if (EditorApplication.isPlaying && !string.IsNullOrEmpty(gameObject.scene.name))
            {
                return;
            }

            // do NOT regenerate GlobalObjectIdHash if Editor is transitioning into or out of PlayMode
            if (!EditorApplication.isPlaying && EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            // Get a global object identifier for this network prefab
            var globalId = GetGlobalId();


            // if the identifier type is 0, then don't update the GlobalObjectIdHash
            if (globalId.identifierType == k_NullObjectType)
            {
                return;
            }

            var oldValue = globalObjectIdHash;
            globalObjectIdHash = XXHash.ToUint32(globalId.ToString());

            // If the GlobalObjectIdHash value changed, then mark the asset dirty
            if (globalObjectIdHash != oldValue)
            {
                // Check if this is an in-scnee placed NetworkObject (Special Case for In-Scene Placed)
                if (!IsEditingPrefab() && gameObject.scene.name != null && gameObject.scene.name != gameObject.name)
                {
                    // Sanity check to make sure this is a scene placed object
                    if (globalId.identifierType != k_SceneObjectType)
                    {
                        // This should never happen, but in the event it does throw and error
                        Debug.LogError($"[{gameObject.name}] is detected as an in-scene placed object but its identifier is of type {globalId.identifierType}! **Report this error**");
                    }

                    // If this is a prefab instance
                    if (PrefabUtility.IsPartOfAnyPrefab(this))
                    {
                        // We must invoke this in order for the modifications to get saved with the scene (does not mark scene as dirty)
                        PrefabUtility.RecordPrefabInstancePropertyModifications(this);
                    }
                }
                else // Otherwise, this is a standard network prefab asset so we just mark it dirty for the AssetDatabase to update it
                {
                    EditorUtility.SetDirty(this);
                }
            }

            // Always check for in-scene placed to assure any previous version scene assets with in-scene place NetworkObjects gets updated
            CheckForInScenePlaced();
        }

        private bool IsEditingPrefab()
        {
            // Check if we are directly editing the prefab
            var stage = PrefabStageUtility.GetPrefabStage(gameObject);

            // if we are not editing the prefab directly (or a sub-prefab), then return the object identifier
            if (stage == null || stage.assetPath == null)
            {
                return false;
            }
            
            return true;
        }

        /// <summary>
        /// This checks to see if this NetworkObject is an in-scene placed prefab instance. If so it will 
        /// automatically find the source prefab asset's GlobalObjectIdHash value, assign it to 
        /// InScenePlacedSourceGlobalObjectIdHash and mark this as being in-scene placed.
        /// </summary>
        /// <remarks>
        /// This NetworkObject is considered an in-scene placed prefab asset instance if it is:
        /// - Part of a prefab
        /// - Not being directly edited
        /// - Within a valid scene that is part of the scenes in build list
        /// (In-scene defined NetworkObjects that are not part of a prefab instance are excluded.)
        /// </remarks>
        private void CheckForInScenePlaced()
        {
            if (PrefabUtility.IsPartOfAnyPrefab(this) && !IsEditingPrefab() && gameObject.scene.IsValid() && gameObject.scene.isLoaded)
            {
                var prefab = PrefabUtility.GetCorrespondingObjectFromSource(gameObject);
                var assetPath = AssetDatabase.GetAssetPath(prefab);
                var sourceAsset = AssetDatabase.LoadAssetAtPath<NetworkObject>(assetPath);
                if (sourceAsset != null && sourceAsset.globalObjectIdHash != 0 && inScenePlacedSourceGlobalObjectIdHash != sourceAsset.globalObjectIdHash)
                {
                    inScenePlacedSourceGlobalObjectIdHash = sourceAsset.globalObjectIdHash;
                }
            }
        }

        private GlobalObjectId GetGlobalId()
        {
            var instanceGlobalId = GlobalObjectId.GetGlobalObjectIdSlow(this);

            // If not editing a prefab, then just use the generated id
            var stage = PrefabStageUtility.GetPrefabStage(gameObject);
            if (stage == null || stage.assetPath == null)
            {
                return instanceGlobalId;
            }

            var theAsset = AssetDatabase.LoadAssetAtPath<NetworkObject>(stage.assetPath);
            // If there is no asset at that path (for some odd/edge case reason), return the generated id
            if (theAsset == null)
            {
                return instanceGlobalId;
            }

            // If we can't get the asset GUID and/or the file identifier, then return the object identifier
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(theAsset, out var guid, out long localFileId))
            {
                return instanceGlobalId;
            }

            // Note: If we reached this point, then we are most likely opening a prefab to edit.
            // The instanceGlobalId will be constructed as if it is a scene object, however when it
            // is serialized its value will be treated as a file asset (the "why" to the below code).

            // Construct an imported asset identifier with the type being a source asset object type
            var prefabGlobalIdText = string.Format(k_GlobalIdTemplate, k_SourceAssetObjectType, guid, (ulong)localFileId, 0);

            // If we can't parse the result log an error and return the instanceGlobalId
            if (!GlobalObjectId.TryParse(prefabGlobalIdText, out var prefabGlobalId))
            {
                Debug.LogError($"[GlobalObjectId Gen] Failed to parse ({prefabGlobalIdText}) returning default ({instanceGlobalId})! ** Please Report This Error **");
                return instanceGlobalId;
            }

            // Otherwise, return the constructed identifier for the source prefab asset
            return prefabGlobalId;
        }
#endif // UNITY_EDITOR

        internal struct SceneObject
        {
            private byte bitField;
            public uint hash;
            public uint networkObjectId;
            public uint ownerClientId;
            public byte objectType;
            
            public struct TransformData
            {
                public Vector3 position;
                public Quaternion rotation;
                public Vector3 scale;
            }
            
            public TransformData transform;

            public bool hasTransform
            {
                get
                {
                    return ByteUtility.GetBit(bitField, 0);
                }
                set
                {
                    ByteUtility.SetBit(ref bitField, 0, value);
                }
            }

            public void Serialize(BufferWriter writer)
            {
                writer.Write(bitField);
                writer.Write(hash);
                writer.Write(networkObjectId);
                writer.Write(ownerClientId);
                writer.Write(objectType);

                if (hasTransform)
                {
                    writer.Write(transform);
                }
            }

            public void Deserialize(BufferReader reader)
            {
                reader.Read(out bitField);
                reader.Read(out hash);
                reader.Read(out networkObjectId);
                reader.Read(out ownerClientId);
                reader.Read(out objectType);

                if (hasTransform)
                {
                    reader.Read(out transform);
                }
            }
        }

        internal SceneObject GetMessageSceneObject(uint targetClientId)
        {
            var sceneObject = new SceneObject();
            sceneObject.hash = globalObjectIdHash;
            sceneObject.networkObjectId = networkObjectId;
            sceneObject.ownerClientId = ownerClientId;
            sceneObject.objectType = (byte)networkObjectType;
            sceneObject.hasTransform = synchronizeTransform;

            return sceneObject;
        }
        
        public void Spawn()
        {
            SpawnInternal(NetworkManager.ServerClientId);
        }

        private void SpawnInternal(uint clientId)
        {
            if (!networkManager.isListening)
            {
                throw new Exception($"{nameof(NetworkManager)} is not listening, start a server or host before spawning objects");
            }

            if (!networkManager.isServer)
            {
                throw new Exception($"Only server can spawn {nameof(NetworkObject)}s");
            }

            var spawnManager = networkManager.spawnManager;
            spawnManager.SpawnNetworkObjectLocally(this, spawnManager.GetNewNetworkObjectId(), networkObjectType, clientId);
            spawnManager.SendSpawnMessageTo(this, networkManager.connectedClientIds);
        }

        public void Despawn(bool destroyGameObject = false)
        {
            networkManager.spawnManager.DespawnNetworkObject(this, destroyGameObject);
        }
    }
}