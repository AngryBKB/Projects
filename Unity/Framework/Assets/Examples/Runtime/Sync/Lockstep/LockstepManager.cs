using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.Core.Extention;
using Framework.EntityComponent;
using Framework.Logger;
using Framework.Core.Game;

namespace Examples.Lockstep
{
    public class LockstepManager : Singleton<LockstepManager>
    {
        public LockstepWorld world { get; private set; }
        public ISession session { get; private set; }
        public bool isInChasingFrame { get; private set; }
        private readonly Dictionary<ushort, Action<IMessage>> sendMethodMap = new Dictionary<ushort, Action<IMessage>>();

        private LockstepManager()
        {
            sendMethodMap.Add(MessageCode.Lockstep.C_GameLoading, SendLoadingValueHandler);
            sendMethodMap.Add(MessageCode.Lockstep.C_UnitCmd, SendCommandHandler);
        }

        public void Connect(string ip, int port)
        {
            session = GameEntry.net.ConnectWith(ip, port);
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
        }

        private void OnConnect()
        {
            OnConnectAsync().ForgetWithLog(nameof(OnConnect));
        }

        private async UniTask OnConnectAsync()
        {
            var c2s_enterGame = new C2S_EnterGame();
            c2s_enterGame.userId = Player.current.userID;
            var s2c_enterGame = await Call(c2s_enterGame) as S2C_EnterGame;
            if (s2c_enterGame.IsSuccess())
            {
                Enter(s2c_enterGame.gameData, GameMode.MultiPlayer);
            }
            else
            {
                CloseSession();
            }
        }

        private void OnDisconnect()
        {
            session.onConnect -= OnConnect;
            session.onDisconnect -= OnDisconnect;

            session = null;
        }

        public void Enter(GameData gameData, GameMode gameMode)
        {
            world = new LockstepWorld(gameData, gameMode);
            GameEntry.procedure.Change<LockstepProcedure>();
        }

        public void Init()
        {
            LockstepTicker.SetupInstance();
            world.Init();
        }

        public IEnumerator TryStart()
        {
            if (world.isMultiPlayer)
            {
                if (world.serverFrame == 0)
                {
                    yield break;
                }
                
                Start();

                isInChasingFrame = true;
                while (world.frame < world.serverFrame)
                {
                    yield return null;
                }

                isInChasingFrame = false;
            }
            else
            {
                Start();
            }
            
            GameEntry.ui.CloseUI(UIType.LockstepLoading, true);
        }
        
        public void Start()
        {
            world.Start();
            float deltaTime = world.deltaTime;
            LockstepTicker.Instance.SetDeltaTime(deltaTime);
            LockstepTicker.Instance.StartTicking();
            if (world.isSinglePlayer)
            {
                SimulatorServer.SetupInstance();
                SimulatorServer.Instance.SetDeltaTime(deltaTime);
            }
        }

        public void Step(FrameCmd cmd)
        {
            Log.WarningFormat("Step:{0}", cmd.frame);
            world.Step(cmd);
        }

        public void Tick()
        {
            world.Tick();
        }

        private void SendLoadingValueHandler(IMessage message)
        {
            var c_gameLoading = (C_GameLoading) message;
            world.SetGameLoading(new PlayerLoadingData(Player.current.userID, c_gameLoading.value));
        }

        private static void SendCommandHandler(IMessage message)
        {
            var c_unitCmd = (C_UnitCmd) message;
            var cmds = new UnitCmds();
            cmds.id = c_unitCmd.cmds.id;

            var commands = c_unitCmd.cmds.commands;
            if (commands != null && commands.Count > 0)
            {
                cmds.commands = new List<CommandJson>(commands);
            }
            
            SimulatorServer.Instance.OnUnitCmd(c_unitCmd.frame, cmds);
        }
        
        public void Send(IMessage message)
        {
            if (world.isMultiPlayer)
            {
                if (session != null)
                {
                    session.Send(message);
                }
            }
            else
            {
                var code = MessageTypeHelper.GetCode(message.GetType());
                if (sendMethodMap.TryGetValue(code, out var method))
                {
                    method(message);
                }
            }
        }

        public Task<IResponse> Call(IRequest request)
        {
            return session.Call(request);
        }

        public Task Exit()
        {
            if (world.isMultiPlayer)
            {
                var c2s_exitGame = C2S_ExitGame.empty;
                return Call(c2s_exitGame);
            }

            return Task.CompletedTask;
        }

        private void CloseSession()
        {
            if (session != null)
            {
                session.Close();
                session = null;
            }
        }

        public void SetSession(ISession newSession)
        {
            session = newSession;
        }

        public override void Dispose()
        {
            CloseSession();

            if (LockstepTicker.hasInstance)
            {
                LockstepTicker.Instance.StopTicking();
            }

            LockstepTicker.TryDispose();
            SimulatorServer.TryDispose();

            SyncViewManager.RemoveAll();

            if (world != null)
            {
                ObjectBase.Destroy(world);
                world = null;
            }

            base.Dispose();
        }
    }
}
