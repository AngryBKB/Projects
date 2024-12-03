using System;
using System.Collections;
using Framework.Core;
using Framework.Core.Extention;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class LockstepManager : Singleton<LockstepManager>
    {
        public LockstepWorld world { get; private set; }

        private LockstepManager()
        {
            
        }

        public void Connect(string ip, int port)
        {
            world = LockstepWorld.Create(GameMode.MultiPlayer);
            
            var session = GameEntry.net.ConnectWith(ip, port);
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;

            world.session.SetSession(session);
        }

        private async void OnConnect()
        {
            var c2s_enterGame = new C2S_EnterGame();
            c2s_enterGame.userId = Player.current.userID;
            var s2c_enterGame = await world.session.Call(c2s_enterGame) as S2C_EnterGame;
            if (s2c_enterGame.IsSuccess())
            {
                Enter(s2c_enterGame.gameData);
                GameEntry.procedure.Change<LockstepProcedure>();
            }
            else
            {
                Dispose();
            }
        }

        private void OnDisconnect()
        {
            
        }

        public void Create(GameData gameData, GameMode gameMode)
        {
            world = LockstepWorld.Create(gameMode);
            Enter(gameData);
            
            GameEntry.procedure.Change<LockstepProcedure>();
        }

        private void Enter(GameData gameData)
        {
            LockstepTicker.Instance.SetDeltaTime(gameData.deltaTime);
            world.Enter(gameData);
        }

        public void Init()
        {
            LockstepTicker.Instance.Init();
            //MoverMoveManager.Instance.Init();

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
                
                LockstepTicker.Instance.SetSpeed(6);
                while (world.frame < world.serverFrame)
                {
                    yield return null;
                }
            
                LockstepTicker.Instance.SetSpeed(1);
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
        }

        public void Step(FrameCmd cmd)
        {
            world.Step(cmd);
        }

        public void Tick()
        {
            world.Tick();
        }

        public void SendLoadingValue(float value)
        {
            if (world.isMultiPlayer)
            {
                var c_gameLoading = new C_GameLoading();
                c_gameLoading.value = value;
                world.session.Send(c_gameLoading);
            }
            else
            {
                world.SetGameLoading(new PlayerLoadingData(Player.current.userID, value));
            }
        }

        public async void Exit(Action action)
        {
            if (world.isMultiPlayer)
            {
                var c2s_exitGame = new C2S_ExitGame();
                await world.session.Call(c2s_exitGame);
            }

            if (action != null)
            {
                action();
            }
        }

        public override void Dispose()
        {
            //MoverMoveManager.Instance.Dispose();
            LockstepTicker.Instance.Dispose();

            SyncViewManager.RemoveAll();

            if (world != null)
            {
                if (world.isMultiPlayer)
                {
                    world.session.Close();
                }
                
                ObjectBase.Destroy(world);
                world = null;
            }

            base.Dispose();
        }
    }
}