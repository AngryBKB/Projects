using System;
using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Extention;

namespace Examples.Lockstep
{
    public static class LockstepServerLocalListener
    {
        private static readonly Dictionary<ushort, Action<IMessage>> sendMethodMap = new Dictionary<ushort, Action<IMessage>>();

        public static void Init()
        {
            LockstepServer.Instance.events.Add(LockstepServerEvent.OnAddPlayer, OnAddPlayer);
            LockstepServer.Instance.events.Add(LockstepServerEvent.OnRemovePlayer, OnRemovePlayer);
            LockstepServer.Instance.events.Add(LockstepServerEvent.EnterGame, EnterGame);
            LockstepServer.Instance.events.Add(LockstepServerEvent.StartGame, StartGame);
            LockstepServer.Instance.events.Add(LockstepServerEvent.TickLoading, TickLoading);
            LockstepServer.Instance.events.Add(LockstepServerEvent.OnServerSendMessage, OnServerSendMessage);
            
            sendMethodMap.Add(MessageCode.Lockstep.C_GameLoading, SendLoadingValueHandler);
            sendMethodMap.Add(MessageCode.Lockstep.C_UnitCmd, SendCommandHandler);
        }

        private static void OnAddPlayer(params object[] args)
        {
            var data = (PlayerLan) args[0];
            RoomManager.Instance.OnPlayerEnter(new RoomPlayerData() {id = data.id, name = data.name});
        }

        private static void OnRemovePlayer(params object[] args)
        {
            var playerId = (int) args[0];
            RoomManager.Instance.OnPlayerLeave(playerId);
        }

        private static void EnterGame(params object[] args)
        {
            GameEntry.procedure.Change<LockstepLanProcedure>();
        }

        private static void StartGame(params object[] args)
        {
            GameEntry.ui.CloseUI(UIType.LockstepLoading, true);
        }

        private static void TickLoading(params object[] args)
        {
            
        }

        private static void OnServerSendMessage(params object[] args)
        {
            var message = (IMessage) args[0];
            var code = MessageTypeHelper.GetCode(message.GetType());
            if (sendMethodMap.TryGetValue(code, out var method))
            {
                method(message);
            }
        }
        
        private static void SendLoadingValueHandler(IMessage message)
        {
            var c_gameLoadingLan = (C_GameLoadingLan) message;
            LockstepServer.Instance.SetPlayerLoading(new PlayerLoadingData(Player.current.userID, c_gameLoadingLan.value));
        }

        private static void SendCommandHandler(IMessage message)
        {
            var c_unitCmd = (C_UnitCmd) message;
            LockstepServer.Instance.OnUnitCmd(c_unitCmd.frame, c_unitCmd.cmds);
        }

        public static void Dispose()
        {
            LockstepServer.Instance.events.Remove(LockstepServerEvent.OnAddPlayer, OnAddPlayer);
            LockstepServer.Instance.events.Remove(LockstepServerEvent.OnRemovePlayer, OnRemovePlayer);
            LockstepServer.Instance.events.Remove(LockstepServerEvent.EnterGame, EnterGame);
            LockstepServer.Instance.events.Remove(LockstepServerEvent.OnServerSendMessage, OnServerSendMessage);
            LockstepServer.Instance.events.Remove(LockstepServerEvent.StartGame, StartGame);
            LockstepServer.Instance.events.Remove(LockstepServerEvent.TickLoading, TickLoading);
        }
    }
}