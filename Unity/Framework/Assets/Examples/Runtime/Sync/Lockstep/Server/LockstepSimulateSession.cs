using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.ECS;
using Framework.Core.Extention;
using Framework.Core.Game;

namespace Examples.Lockstep
{
    public class LockstepSimulateSession : Entity, ISession, IEntityOwner
    {
#pragma warning disable CS0067
        public event Action onConnect;
        public event Action onDisconnect;
        public event Action<IRequest> onRequest;
        public event Action<IResponse> onResponse;
        public event Action<IMessage> onMessage; 
        public event Action onDispose;
#pragma warning restore CS0067

        private readonly Dictionary<ushort, Func<IRequest, IResponse>> requestHandlers = new Dictionary<ushort, Func<IRequest, IResponse>>(1);
        private readonly Dictionary<ushort, Action<IMessage>> messageHandlers = new Dictionary<ushort, Action<IMessage>>(8);

        public LockstepSimulateSession()
        {
            requestHandlers.Add( MessageCode.Lockstep.C2S_LeaveRoom, RequestLeaveRoom);
            requestHandlers.Add(MessageCode.Lockstep.C2S_ExitGame, RequestExitGame);
            
            messageHandlers.Add(MessageCode.Lockstep.S_EnterRoom, OnEnterRoom);
            messageHandlers.Add(MessageCode.Lockstep.S_LeaveRoom, OnLeaveRoom);
            messageHandlers.Add(MessageCode.Lockstep.S_EnterGameLan, OnEnterGame);
            messageHandlers.Add(MessageCode.Lockstep.C_GameLoading, OnGameLoading);
            messageHandlers.Add(MessageCode.Lockstep.S_GameLoadings, OnGameLoadings);
            messageHandlers.Add(MessageCode.Lockstep.S_StartGame, OnStartGame);
            messageHandlers.Add(MessageCode.Lockstep.C_UnitCmd, OnUnitCmd);
            messageHandlers.Add(MessageCode.Lockstep.S_StepGame, OnStepGame);
        }
        
        public void Call(IRequest request, Action<IResponse> action)
        {
            var code = CommandTypeHelper.GetCode(request.GetType());
            if (requestHandlers.TryGetValue(code, out var handler))
            {
                var response = handler(request);
                if (action != null)
                {
                    action(response);
                }
            }
            else
            {
                throw new NotImplementedException(code.ToString());
            }
        }

        public Task<IResponse> Call(IRequest request)
        {
            var code = MessageTypeHelper.GetCode(request.GetType());
            if (requestHandlers.TryGetValue(code, out var handler))
            {
                var response = handler(request);
                var tcs = new TaskCompletionSource<IResponse>();
                tcs.SetResult(response);
                return tcs.Task;
            }

            throw new NotImplementedException(code.ToString());
        }

        public void Send(IMessage message)
        {
            var code = MessageTypeHelper.GetCode(message.GetType());
            if (messageHandlers.TryGetValue(code, out var handler))
            {
                handler(message);
            }
            else
            {
                throw new NotImplementedException(code.ToString());
            }
        }

        public void Reply(IResponse response)
        {
            throw new NotImplementedException();
        }

        public void ForceUpdate()
        {
            throw new NotImplementedException();
        }

        private static IResponse RequestLeaveRoom(IRequest request)
        {
            var s2c_leaveRoom = new S2C_Response();
            s2c_leaveRoom.rpcId = request.rpcId;
            
            return s2c_leaveRoom;
        }
        
        private static IResponse RequestExitGame(IRequest request)
        {
            var s2c_exitGame = new S2C_ExitGame();
            s2c_exitGame.rpcId = request.rpcId;

            return s2c_exitGame;
        }

        private static void OnEnterRoom(IMessage message)
        {
            var s_enterRoom = (S_EnterRoom) message;
            RoomManager.Instance.OnPlayerEnter(s_enterRoom.data);
        }

        private static void OnLeaveRoom(IMessage message)
        {
            var s_leaveRoom = (S_LeaveRoom) message;
            RoomManager.Instance.OnPlayerLeave(s_leaveRoom.id);
        }
        
        private static void OnEnterGame(IMessage message)
        {
            var s_enterGameLan = (S_EnterGameLan) message;
            LockstepServer.Instance.EnterGame(s_enterGameLan.gameData);
        }

        private void OnGameLoading(IMessage message)
        {
            var c_gameLoading = (C_GameLoading) message;
            var playerId = GetComponent<PlayerIDComponent>().playerID;
            LockstepServer.Instance.SetPlayerLoading(new PlayerLoadingData()
            {
                userID = playerId, percent = c_gameLoading.value
            });
        }
        
        private static void OnGameLoadings(IMessage message)
        {
            //ignore
        }

        private static void OnStartGame(IMessage message)
        {
            LockstepManager.Instance.Start();
            GameEntry.ui.CloseUI(UIType.LockstepLoading, true);
        }

        private static void OnStepGame(IMessage message)
        {
            var s_stepGame = (S_StepGame) message;
            LockstepManager.Instance.world.Step(s_stepGame.cmd);
        }

        private static void OnUnitCmd(IMessage message)
        {
            var c_unitCmd = (C_UnitCmd) message;
            var cmds = new UnitCmds();
            cmds.id = c_unitCmd.cmds.id;

            var commands = c_unitCmd.cmds.commands;
            if (commands != null && commands.Count > 0)
            {
                cmds.commands = new List<CommandJson>(commands);
            }
            
            LockstepServer.Instance.OnUnitCmd(c_unitCmd.frame, cmds);
        }

        public Entity GetEntity()
        {
            return this;
        }

        public void Close()
        {
            
        }
    }
}