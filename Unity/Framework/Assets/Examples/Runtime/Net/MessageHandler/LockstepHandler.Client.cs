using Framework.Core.Extension;
using Framework.Network;
using Framework.Core.Game;

namespace Examples.Lockstep
{
    [MessageHandler(code = MessageCode.Lockstep.S_EnterRoom)]
    [MessageHandler(code = MessageCode.Lockstep.S_LeaveRoom)]
    [MessageHandler(code = MessageCode.Lockstep.S_SetHomeowner)]
    [MessageHandler(code = MessageCode.Lockstep.S_EnterGame)]
    [MessageHandler(code = MessageCode.Lockstep.S_GameLoadings)]
    [MessageHandler(code = MessageCode.Lockstep.S_StartGame)]
    [MessageHandler(code = MessageCode.Lockstep.S_StepGame)]
    public class LockstepHandler : IMessageHandler
    {
        public void Run(Session session, ushort code, IMessage message)
        {
            switch (code)
            {
                case MessageCode.Lockstep.S_EnterRoom:
                    EnterRoomHandler(session, (S_EnterRoom) message);
                    break;
                case MessageCode.Lockstep.S_LeaveRoom:
                    LeaveRoomHandler(session, (S_LeaveRoom) message);
                    break;
                case MessageCode.Lockstep.S_SetHomeowner:
                    SetHomeownerHandler(session, (S_SetHomeowner) message);
                    break;
                case MessageCode.Lockstep.S_EnterGame:
                    EnterGameHandler(session, (S_EnterGame) message);
                    break;
                case MessageCode.Lockstep.S_GameLoadings:
                    GameLoadingsHandler(session, (S_GameLoadings) message);
                    break;
                case MessageCode.Lockstep.S_StartGame:
                    StartGameHandler(session, (S_StartGame) message);
                    break;
                case MessageCode.Lockstep.S_StepGame:
                    StepGameHandler(session, (S_StepGame) message);
                    break;
            }
        }
        
        private static void EnterRoomHandler(Session session, S_EnterRoom message)
        {
            RoomManager.Instance.OnPlayerEnter(message.data);
        }
        
        private static void LeaveRoomHandler(Session session, S_LeaveRoom message)
        {
            RoomManager.Instance.OnPlayerLeave(message.id);
        }

        private static void SetHomeownerHandler(Session session, S_SetHomeowner message)
        {
            RoomManager.Instance.OnSetHomeowner(message.id);
        }
        
        private static void EnterGameHandler(Session session, S_EnterGame message)
        {
            LockstepManager.Instance.Connect(message.ip, message.port);
        }
        
        private static void GameLoadingsHandler(Session session, S_GameLoadings message)
        {
            LockstepManager.Instance.world.SetGameLoadings(message.datas);
        }
        
        private static void StartGameHandler(Session session, S_StartGame message)
        {
            LockstepManager.Instance.Start();
            GameEntry.ui.CloseUI(UIType.LockstepLoading, true);
        }

        private static void StepGameHandler(Session session, S_StepGame message)
        {
            LockstepManager.Instance.Step(message.cmd);
        }
    }
}