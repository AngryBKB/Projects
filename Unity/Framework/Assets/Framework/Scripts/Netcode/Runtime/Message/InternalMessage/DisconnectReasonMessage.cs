using Framework.Logger;
using Framework.Serialization;

namespace Framework.Netcode
{
    internal struct DisconnectReasonMessage : INetworkMessage
    {
        public string reason;
        
        public void Serialize(BufferWriter writer)
        {
            writer.Write(reason);
        }

        public bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context)
        {
            reader.Read(out reason);
            return true;
        }

        public void Handle(NetworkConnection connection, in NetworkMessageContext context)
        {
            Log.WarningFormat("Disconnect reason: {0}", reason);
            context.networkManager.connectionManager.disconnectReason = reason;
        }

        public void Dispose()
        {
            
        }
    }
}