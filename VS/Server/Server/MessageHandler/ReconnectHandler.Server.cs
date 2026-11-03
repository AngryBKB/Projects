using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Network;

namespace Examples
{
    [MessageHandler(code = MessageCode.C2S_Reconnect)]
    public class ReconnectHandler : IRequestHandler
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            var c2s = (C2S_Reconnect)request;
            var response = new S2C_Reconnect();
            response.rpcId = c2s.rpcId;

            var players = session.GetEntity().GetComponentInParent<PlayersComponent>();
            var error = players.TryReconnect(session, c2s.reconnectToken, out var login, out var nextToken);
            response.error = error;
            if (error == 0 && login != null)
            {
                response.reconnectToken = nextToken;
                response.player = login.player.playerData;
                response.generation = login.generation;
                response.time = Time.time;
                response.timeZoneFromTicks = Time.timeZone.Ticks;
            }

            session.Reply(response);
        }
    }
}
