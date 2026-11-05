using Framework.Network;

namespace Examples.StateSync
{
    [MessageHandler(code = MessageCode.S_EnterLobby)]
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
    
    [MessageHandler(code = MessageCode.S_LeaveLobby)]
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

    [MessageHandler(code = MessageCode.S_UnitCommand)]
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

    [MessageHandler(code = MessageCode.S_UnitState)]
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

    [MessageHandler(code = MessageCode.S_LobbySnapshot)]
    public class LobbySnapshotHandler : MessageHandler<S_LobbySnapshot>
    {
        protected override void Run(Session session, S_LobbySnapshot message)
        {
            if (Player.current == null || message == null)
            {
                return;
            }

            var lobby = Player.current.GetChild<Lobby>();
            if (!message.inLobby)
            {
                if (lobby != null)
                {
                    lobby.Exit();
                    Framework.EntityComponent.ObjectBase.Destroy(lobby);
                }

                return;
            }

            if (lobby == null)
            {
                lobby = Lobby.Create(Player.current);
            }

            lobby.ApplySnapshot(message.units);
        }
    }
}