using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extention;

namespace Examples
{
    [MessageHandler(MessageCode.Lockstep.C2S_Login)]
    public class LoginLanHandler : IRequestHandler
    {
        public void Run(Session session, ushort code, IRequest request)
        {
            var c2s_loginLan = (C2S_LoginLan)request;
            var id = LockstepServer.Instance.Login(c2s_loginLan.name, session);
            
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

    [MessageHandler(MessageCode.Lockstep.C2S_Quit)]
    public class QuitLanHandler : RequestHandler<C2S_Quit, S2C_Quit>
    {
        protected override void Run(Session session, C2S_Quit request, S2C_Quit response)
        {
            var id = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.Quit(id);

            session.Reply(response);
        }
    }

    [MessageHandler(MessageCode.Lockstep.S_Login)]
    [MessageHandler(MessageCode.Lockstep.S_Quit)]
    [MessageHandler(MessageCode.Lockstep.S_EnterGameLan)]
    [MessageHandler(MessageCode.Lockstep.C_GameLoadingLan)]
    [MessageHandler(MessageCode.Lockstep.S_GameLoadingsLan)]
    public class LockstepLanHandler : IMessageHandler
    {
        public void Run(Session session, ushort code, IMessage message)
        {
            switch (code)
            {
                case MessageCode.Lockstep.S_Login:
                    S_Login(session, (S_Login) message);
                    break;
                case MessageCode.Lockstep.S_Quit:
                    S_Quit(session, (S_Quit) message);
                    break;
                case MessageCode.Lockstep.S_EnterGameLan:
                    S_EnterGameLan(session, (S_EnterGameLan) message);
                    break;
                case MessageCode.Lockstep.C_GameLoadingLan:
                    C_GameLoadingLan(session, (C_GameLoadingLan) message);
                    break;
                case MessageCode.Lockstep.S_GameLoadingsLan:
                    S_GameLoadings(session, (S_GameLoadingsLan) message);
                    break;
                case MessageCode.Lockstep.S_StartGameLan:
                    S_StartGameLan(session, (S_StartGameLan) message);
                    break;
            }
        }

        private static void S_Login(Session session, S_Login message)
        {
            RoomManager.Instance.OnPlayerEnter(message.data);
        }
        
        private static void S_Quit(Session session, S_Quit message)
        {
            RoomManager.Instance.OnPlayerLeave(message.playerId);
        }
        
        private static void S_EnterGameLan(Session session, S_EnterGameLan message)
        {
            LockstepServer.Instance.ClientEnterGame(message.gameData);
            GameEntry.procedure.Change<LockstepLanProcedure>();
        }

        private static void C_GameLoadingLan(Session session, C_GameLoadingLan message)
        {
            var playerId = session.GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.SetPlayerLoading(new PlayerLoadingData()
            {
                userID = playerId, percent = message.value
            });
        }

        private static void S_GameLoadings(Session session, S_GameLoadingsLan message)
        {
            LockstepServer.Instance.world.SetGameLoadings(message.datas);
        }

        private static void S_StartGameLan(Session session, S_StartGameLan message)
        {
            LockstepServer.Instance.ClientStartGame();
            GameEntry.ui.CloseUI(UIType.LockstepLoading, true);
        }
    }
}