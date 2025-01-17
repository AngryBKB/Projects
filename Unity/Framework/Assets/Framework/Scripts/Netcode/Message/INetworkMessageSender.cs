namespace Framework.Netcode
{
    public interface INetworkMessageSender
    {
        void Send(int clientId, BufferWriter buffer);
    }
}