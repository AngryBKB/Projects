using Framework.Netcode;
using Framework.Serialization;
using UnityEngine;

namespace Examples.Extension
{
    public static class Extensions
    {
        public static void Write(this BufferWriter writer, NetworkManager networkManager, NetworkObject value)
        {
            writer.Write(value.networkObjectId);
        }
        
        public static void Read(this BufferReader reader, NetworkManager networkManager, out NetworkObject value)
        {
            reader.Read(out uint networkObjectId);
            if (networkObjectId > 0 && networkManager != null)
            {
                networkManager.spawnManager.FindSpawnedNetworkObject(networkObjectId, out value);
            }
            else
            {
                value = null;
            }
        }

        public static void Write(this BufferWriter writer, NetworkManager networkManager, NetworkBehaviour value)
        {
            var networkObject = value.networkObject;
            writer.Write(networkObject.networkObjectId);
            
            writer.Write(value.GetBehaviourId());
        }
        
        public static void Read(this BufferReader reader, NetworkManager networkManager, out NetworkBehaviour value)
        {
            reader.Read(out uint networkObjectId);
            reader.Read(out byte behaviourId);
            if (networkObjectId > 0 && networkManager != null)
            {
                if (networkManager.spawnManager.FindSpawnedNetworkObject(networkObjectId, out var networkObject))
                {
                    networkObject.TryGetNetworkBehaviour(behaviourId, out value);
                }
                else
                {
                    value = null;
                }
            }
            else
            {
                value = null;
            }
        }

        public static void Write<T>(this BufferWriter writer, NetworkManager networkManager, T value) where T : NetworkBehaviour
        {
            var networkObject = value.networkObject;
            writer.Write(networkObject.networkObjectId);
            
            writer.Write(value.GetBehaviourId());
        }
        
        public static void Write(this BufferWriter writer, NetworkManager networkManager, GameObject value)
        {
            var networkObject = value.GetComponent<NetworkObject>();
            Write(writer, networkManager, networkObject);
        }
        
        public static void Read(this BufferReader reader, NetworkManager networkManager, out GameObject value)
        {
            Read(reader, networkManager, out NetworkObject networkObject);
            if (networkObject != null)
            {
                value = networkObject.gameObject;
            }
            else
            {
                value = null;
            }
        }
    }
}

