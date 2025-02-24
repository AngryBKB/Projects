using Framework.Netcode;
using Framework.Serialization;

namespace Examples.Extension
{
    public static class Extensions
    {
        public static void Read(this BufferReader reader, NetworkManager networkManager, out NetworkObject value)
        {
            reader.Read(out uint networkObjectId);
            if (networkManager != null)
            {
                networkManager.spawnManager.FindSpawnedNetworkObject(networkObjectId, out value);
            }
            else
            {
                value = null;
            }
        }
        
        public static void Write(this BufferWriter writer, NetworkManager networkManager, NetworkObject value)
        {
            writer.Write(value.networkObjectId);
        }
    }
}

