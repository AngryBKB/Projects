using Examples.Lockstep;
using Examples.StateSync;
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

            var players = session.GetComponentInParent<PlayersComponent>();
            var error = players.TryReconnect(session, c2s.reconnectToken, out var login, out var nextToken);
            response.error = error;
            if (error == 0 && login != null)
            {
                response.reconnectToken = nextToken;
                response.player = login.player.playerData;
                response.generation = login.generation;
                response.time = Time.time;
                response.timeZoneFromTicks = Time.timeZone.Ticks;
                SendSnapshots(session, login.player);
            }

            session.Reply(response);
        }

        private static void SendSnapshots(Session session, Player player)
        {
            var owner = session.GetEntity();
            var scene = owner != null ? owner.parent : null;
            if (scene == null || player == null)
            {
                return;
            }

            var rooms = scene.GetComponent<RoomsComponent>();
            var room = rooms != null ? rooms.FindRoomByPlayerId(player.userID) : null;
            if (room != null)
            {
                session.Send(room.CreateSnapshot());
            }
            else
            {
                session.Send(new S_RoomSnapshot());
            }

            var lobby = scene.GetChild<Lobby>();
            var unit = lobby != null ? lobby.FindUnit(player.userID) : null;
            if (unit != null)
            {
                session.Send(lobby.CreateSnapshot());
            }
            else
            {
                session.Send(new S_LobbySnapshot());
            }
        }
    }
}
