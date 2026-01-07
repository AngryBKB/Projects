using Examples.Lockstep;
using Framework.Core.Game;
using Framework.Network;
using Framework.ECS;

namespace Examples
{
    [MessageHandler(code = MessageCode.Lockstep.C2S_Login)]
    public class LoginLanHandler : IRequestHandler
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            var c2s_loginLan = (C2S_LoginLan)request;
            var id = LockstepServer.Instance.Login(c2s_loginLan.name, session as ISession);
            
            var s2c_loginLan = new S2C_LoginLan();
            s2c_loginLan.rpcId = request.rpcId;
            if (id > 0)
            {
                s2c_loginLan.id = id;
                s2c_loginLan.roomData = LockstepServer.Instance.GetRoomData();
            }
            else
            {
                s2c_loginLan.error = NetError.ERR_ENTERROOM_FAILED;
            }

            session.Reply(s2c_loginLan);
            LockstepServer.Instance.CheckState();
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C2S_Quit)]
    public class QuitLanHandler : RequestHandler<C2S_Quit, S2C_Quit>
    {
        protected override void Run(Session session, C2S_Quit request, S2C_Quit response)
        {
            var id = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.Quit(id);

            session.Reply(response);
            session.Close();
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.S_Login)]
    [MessageHandler(code = MessageCode.Lockstep.S_Quit)]
    [MessageHandler(code = MessageCode.Lockstep.S_EnterGameLan)]
    [MessageHandler(code = MessageCode.Lockstep.C_GameLoading)]
    [MessageHandler(code = MessageCode.Lockstep.C_UnitCmd)]
    public class LockstepLanHandler : IMessageHandler
    {
        public void Run(Session session, ushort code, IMessage message)
        {
            switch (code)
            {
                case MessageCode.Lockstep.S_Login:
                    OnLogin(session, (S_Login) message);
                    break;
                case MessageCode.Lockstep.S_Quit:
                    OnQuit(session, (S_Quit) message);
                    break;
                case MessageCode.Lockstep.S_EnterGameLan:
                    OnEnterGame(session, (S_EnterGameLan) message);
                    break;
                case MessageCode.Lockstep.C_GameLoading:
                    OnGameLoading(session, (C_GameLoading) message);
                    break;
                case MessageCode.Lockstep.C_UnitCmd:
                    OnUnitCmd(session, (C_UnitCmd) message);
                    break;
            }
        }

        private static void OnLogin(Session session, S_Login message)
        {
            RoomManager.Instance.OnPlayerEnter(message.data);
        }
        
        private static void OnQuit(Session session, S_Quit message)
        {
            RoomManager.Instance.OnPlayerLeave(message.playerId);
        }
        
        private static void OnEnterGame(Session session, S_EnterGameLan message)
        {
            LockstepServer.Instance.EnterGame(message.gameData);
        }

        private static void OnGameLoading(Session session, C_GameLoading message)
        {
            var playerId = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.SetPlayerLoading(new PlayerLoadingData()
            {
                userID = playerId, percent = message.value
            });
        }

        private static void OnUnitCmd(Session session, C_UnitCmd message)
        {
            LockstepServer.Instance.OnUnitCmd(message.frame, message.cmds);
        }
    }
}