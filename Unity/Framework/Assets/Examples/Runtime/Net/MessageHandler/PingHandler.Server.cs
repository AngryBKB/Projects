#if Server
using Framework.Core;
using Framework.Network;

namespace Examples
{
    [MessageHandler(MessageCode.C2S_Ping)]
    public class PingHandler : IRequestHandler
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            var c2s_ping = (C2S_Ping)request;
            var s2c_ping = new S2C_Ping
            {
                rpcId = c2s_ping.rpcId,
                clientTime = c2s_ping.time,
                serverTime = Time.time
            };

            var player = session.GetComponent<PlayerComponent>().player;
            var pingComponent = player.GetComponent<PingComponent>();
            pingComponent.ReceivePing((float)(s2c_ping.serverTime - c2s_ping.time));
            
            session.Reply(s2c_ping);
        }
    }
}
#endif