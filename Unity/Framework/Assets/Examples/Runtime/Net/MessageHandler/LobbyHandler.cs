using Framework.Core;
#if Server
using System.Collections.Generic;
#endif

namespace Examples.StateSync
{
#if Server
    [Message(MessageCode.C2S_EnterLobby, MessageAttribute.Type.Handler)]
    public class EnterLobbyHandler : RequestHandler<C2S_EnterLobby>
    {
        protected override void Run(Session session, C2S_EnterLobby request)
        {
            var lobby = session.parent.GetChild<Lobby>();
            if (lobby == null)
            {
                lobby = new Lobby(session.parent);
            }

            IResponse response;
            var player = session.GetComponent<PlayerComponent>().player;
            if (lobby.Enter(player, out var unit))
            {
                var s2c_enterLobby = new S2C_EnterLobby();

                S_EnterLobby s_enterLobby = null;
                var unitInfos = new List<UnitInfo>();
                foreach (var u in lobby.units)
                {
                    var state = u.GetCurrState();
                    unitInfos.Add(new UnitInfo() { data = new UnitData() { id = u.player.userID, name = u.player.userName }, state = state });

                    if (unit != u)
                    {
                        if (s_enterLobby == null)
                        {
                            s_enterLobby = new S_EnterLobby
                            {
                                unit = new UnitInfo() { data = new UnitData() { id = unit.player.userID, name = unit.player.userName }, state = unit.GetCurrState() }
                            };
                        }

                        u.player.session.Send(s_enterLobby);
                    }
                }

                s2c_enterLobby.units = unitInfos;
                response = s2c_enterLobby;
            }
            else
            {
                response = new S2C_Response();
                response.error = NetError.ERR_ENTERLOBBY_FAILED;
            }

            response.rpcId = request.rpcId;
            session.Reply(response);
        }
    }

    [Message(MessageCode.C2S_LeaveLobby, MessageAttribute.Type.Handler)]
    public class LeaveLobbyHandler : RequestHandler<C2S_LeaveLobby>
    {
        protected override void Run(Session session, C2S_LeaveLobby request)
        {
            var response = new S2C_Response
            {
                rpcId = request.rpcId
            };

            var lobby = session.parent.GetChild<Lobby>();
            if (lobby != null)
            {
                var player = session.GetComponent<PlayerComponent>().player;
                if (lobby.Leave(player))
                {
                    var count = lobby.units.Count;
                    if (count > 0)
                    {
                        var s_leaveLobby = new S_LeaveLobby()
                        {
                            id = player.userID
                        };

                        for (var i = 0; i < count; i++)
                        {
                            var unit = lobby.units[i];
                            unit.player.session.Send(s_leaveLobby);
                        }
                    }
                }
                else
                {
                    response.error = NetError.ERR_LEAVELOBBY_FAILED;
                }
            }
            else
            {
                response.error = NetError.ERR_LEAVELOBBY_FAILED;
            }

            session.Reply(response);
        }
    }

    [Message(MessageCode.C_UnitCommand, MessageAttribute.Type.Handler)]
    public class UnitCommandHandler : MessageHandler<C_UnitCommand>
    {
        protected override void Run(Session session, C_UnitCommand request)
        {
            var lobby = session.parent.GetChild<Lobby>();
            if (lobby != null)
            {
                var player = session.GetComponent<PlayerComponent>().player;
                lobby.OnUnitCommand(player.userID, request.command);
            }
        }
    }
#else
    [Message(MessageCode.S_EnterLobby, MessageAttribute.Type.Handler)]
    public class EnterLobbyHandler : MessageHandler<S_EnterLobby>
    {
        protected override void Run(Session session, S_EnterLobby message)
        {
            var lobby = Player.current.GetChild<Lobby>();
            if (lobby != null)
            {
                lobby.UnitEnter(message.unit);
            }
        }
    }
    
    [Message(MessageCode.S_LeaveLobby, MessageAttribute.Type.Handler)]
    public class LeaveLobbyHandler : MessageHandler<S_LeaveLobby>
    {
        protected override void Run(Session session, S_LeaveLobby message)
        {
            var lobby = Player.current.GetChild<Lobby>();
            if (lobby != null)
            {
                lobby.UnitLeave(message.id);
            }
        }
    }

    [Message(MessageCode.S_UnitCommand, MessageAttribute.Type.Handler)]
    public class UnitCommandHandler : MessageHandler<S_UnitCommand>
    {
        protected override void Run(Session session, S_UnitCommand message)
        {
            var lobby = Player.current.GetChild<Lobby>();
            if (lobby != null)
            {
                lobby.localUnit.OnAckCommand(message.commands);
            }
        }
    }

    [Message(MessageCode.S_UnitState, MessageAttribute.Type.Handler)]
    public class UnitStateHandler : MessageHandler<S_UnitState>
    {
        protected override void Run(Session session, S_UnitState message)
        {
            var lobby = Player.current.GetChild<Lobby>();
            if (lobby != null)
            {
                lobby.OnUnitState(message.states);
            }
        }
    }
#endif
}