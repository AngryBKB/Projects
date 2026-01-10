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
    
    [MessageHandler(code = MessageCode.Lockstep.C2S_LeaveRoom)]
    public class LeaveRoomLanHandler : RequestHandler<C2S_LeaveRoom, S2C_Response>
    {
        protected override void Run(Session session, C2S_LeaveRoom request, S2C_Response response)
        {
            var id = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.OnLeaveRoom(id);

            session.Reply(response);
            session.Close();
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.C2S_ExitGame)]
    public class ExitGameLanHandler : RequestHandler<C2S_ExitGame, S2C_ExitGame>
    {
        protected override void Run(Session session, C2S_ExitGame request, S2C_ExitGame response)
        {
            var id = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.OnLeaveRoom(id);
            
            session.Reply(response);
            session.Close();
        }
    }

    [MessageHandler(code = MessageCode.Lockstep.S_Login)]
    [MessageHandler(code = MessageCode.Lockstep.S_LeaveRoomLan)]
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
                case MessageCode.Lockstep.S_LeaveRoomLan:
                    OnLeaveRoom(session, (S_LeaveRoomLan) message);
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
        
        private static void OnLeaveRoom(Session session, S_LeaveRoomLan message)
        {
            RoomManager.Instance.OnPlayerLeave(message.id);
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