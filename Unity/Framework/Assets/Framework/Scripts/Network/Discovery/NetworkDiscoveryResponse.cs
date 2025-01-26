namespace Framework.Netcode
{
    public interface INetworkDiscoveryResponse
    {
        
    }

    public struct NetworkDiscoveryResponse : INetworkDiscoveryResponse
    {
        public uint serverId;

        public override string ToString()
        {
            return serverId.ToString();
        }
    }
}