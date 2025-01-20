using System;

namespace Framework.Netcode
{
    public interface INetworkMessage : IDisposable
    {
        void Serialize(BufferWriter writer);
        bool Deserialize(BufferReader reader, in NetworkMessageContext context);
        void Handle(in NetworkMessageContext context);
    }
}