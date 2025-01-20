using Framework.Network;

namespace Framework.Netcode
{
    public class NetworkSession : Session
    {
        public NetworkSession(NetworkBase network, int channelId) : base(network, channelId)
        {
        }

        public override void OnReceive(byte[] payload, int offset, int count)
        {
            
        }
    }
}