using System;
using Framework.Serialization;

namespace Framework.Netcode
{
    public interface INetworkMessage : IDisposable
    {
        void Serialize(BufferWriter writer);
        bool Deserialize(NetworkConnection connection, BufferReader reader, in NetworkMessageContext context);
        void Handle(NetworkConnection connection, in NetworkMessageContext context);
    }
}