using System;
using Framework.Serialization;
using UnityEngine;

namespace Framework.Netcode
{
    public struct CreateObjetMessage : INetworkMessage
    {
        internal SceneObject sceneObject;
        
        public void Serialize(BufferWriter writer)
        {
            sceneObject.Serialize(writer);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            sceneObject.Deserialize(reader);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = context.networkManager;
            var networkClient = networkManager.networkClient;
            if (connection.isLocalConnection)
            {
                if (networkManager.spawnManager.FindSpawnedNetworkObject(sceneObject.networkObjectId, out var networkObject))
                {
                    networkObject.isClient = true;
                    networkObject.isOwned = sceneObject.isOwned;
                    networkObject.isLocalPlayer = sceneObject.isLocalPlayer;
                    if (sceneObject.isLocalPlayer)
                    {
                        networkClient.playerObject = networkObject;
                    }
                    
                    networkObject.OnStartHost();
                    NetworkClient.InvokeNetworkStartCallbacks(networkObject);
                    networkObject.NotifyAuthority();
                }
            }
            else
            {
                networkClient.SpawnNetworkObject(sceneObject);
            }
            
        }
        
        public void Dispose()
        {
            
        }
    }
    
    internal struct SceneObject
    {
        private byte bitField;
        public uint assetId;
        public uint sceneId;
        public uint networkObjectId;
        public bool isPlayerObject;
        public bool isLocalPlayer;
        public bool isOwned;
        public ArraySegment<byte> payload;

        public struct TransformData
        {
            public Vector3 position;
            public Quaternion rotation;
            public Vector3 scale;
        }

        public TransformData transform;

        public bool hasTransform
        {
            get { return ByteUtility.GetBit(bitField, 0); }
            set { ByteUtility.SetBit(ref bitField, 0, value); }
        }

        public void Serialize(BufferWriter writer)
        {
            writer.Write(bitField);
            writer.Write(assetId);
            writer.Write(sceneId);
            writer.Write(networkObjectId);
            writer.Write(isPlayerObject);
            writer.Write(isLocalPlayer);
            writer.Write(isOwned);
            writer.Write(payload);

            if (hasTransform)
            {
                writer.Write(transform);
            }
        }

        public void Deserialize(BufferReader reader)
        {
            reader.Read(out bitField);
            reader.Read(out assetId);
            reader.Read(out sceneId);
            reader.Read(out networkObjectId);
            reader.Read(out isPlayerObject);
            reader.Read(out isLocalPlayer);
            reader.Read(out isOwned);
            reader.Read(out payload);

            if (hasTransform)
            {
                reader.Read(out transform);
            }
        }
    }
}