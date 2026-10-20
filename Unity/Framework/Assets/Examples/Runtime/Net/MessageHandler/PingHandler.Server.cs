#if Server
using Framework.Core.Game;
using Framework.Network;
using Framework.EntityComponent;

namespace Examples
{
    [MessageHandler(code = MessageCode.C2S_Ping)]
    public class PingHandler : IRequestHandler
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            var c2s_ping = (C2S_Ping)request;
            var s2c_ping = new S2C_Ping
            {
                rpcId = c2s_ping.rpcId,
                clientTime = c2s_ping.clientTime,
                serverTime = Time.time
            };

            var player = session.GetComponent<PlayerComponent>().player;
            var pingComponent = player.GetComponent<PingComponent>();
            pingComponent.ReceivePing(c2s_ping.ping);
            
            session.Reply(s2c_ping);
        }
    }
}
#endif