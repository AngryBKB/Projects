using Framework.Serialization;

namespace Framework.Netcode
{
    public interface INetworkMessageSender
    {
        void Send(uint clientId, BufferWriter buffer);
    }
}