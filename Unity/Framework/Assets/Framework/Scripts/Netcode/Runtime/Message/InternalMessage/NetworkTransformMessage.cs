using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct NetworkTransformMessage : INetworkMessage
    {
        public uint networkObjectId;
        public byte networkBehaviourId;
        public NetworkTransformState state;

        private NetworkTransform networkTransform;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(networkObjectId);
            writer.Write(networkBehaviourId);
            state.Serialize(ref writer);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out networkObjectId);
            if (!connection.networkManager.spawnManager.FindSpawnedNetworkObject(networkObjectId, out var networkObject))
            {
                Log.ErrorFormat("can't find NetworkObject:{0}", networkObjectId);
                return false;
            }
            
            reader.Read(out networkBehaviourId);
            if (!networkObject.TryGetNetworkBehaviour(networkBehaviourId, out networkTransform))
            {
                return false;
            }
            
            state.Deserialize(ref reader);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            var networkManager = connection.networkManager;
            if (!networkTransform.IsServerAuthoritative() && networkManager.isServer)
            {
                networkManager.networkServer.SendToObservers(networkTransform, this, sendToOwner:false);
            }
            
            networkTransform.TransformStateUpdate(in state);
        }
        
        public void Dispose()
        {
            
        }
    }
}