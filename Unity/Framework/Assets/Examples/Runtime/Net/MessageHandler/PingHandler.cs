#if Server
using Framework.Core;

namespace Examples
{
    [Message(MessageCode.C2S_Ping, MessageAttribute.Type.Handler)]
    public partial class PingHandler : IRequestHandler
    {
        public void Run(Session session, IRequest request)
        {
            var c2s_ping = (C2S_Ping)request;
            var s2c_ping = new S2C_Ping
            {
                rpcId = c2s_ping.rpcId,
                clientTime = c2s_ping.time,
                serverTime = Time.time
            };

            var player = session.GetComponent<PlayerComponent>().player;
            var pingComponnet = player.GetComponent<PingComponent>();
            pingComponnet.ReceivePing((float)(s2c_ping.serverTime - c2s_ping.time));
            
            session.Reply(s2c_ping);
        }
    }
}
#endif