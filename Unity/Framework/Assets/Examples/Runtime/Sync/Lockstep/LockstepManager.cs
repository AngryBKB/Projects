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
            world = new LockstepWorld();
            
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

        public void Replay(GameData gameData)
        {
            world = new LockstepWorld(true);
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
            world.Init();
        }

        public IEnumerator TryStart()
        {
            if (world.serverFrame == 0)
            {
                yield break;
            }
            
            Start();
            if (world.isReplay)
            {
                yield break;
            }
            
            LockstepTicker.Instance.SetSpeed(6);
            while (world.frame < world.serverFrame)
            {
                yield return null;
            }
            
            LockstepTicker.Instance.SetSpeed(1);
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
            if (world.serverFrame > 0)
            {
                world.SetGameLoading(new PlayerLoadingData(Player.current.userID, value));
            }
            else
            {
                var c_gameLoading = new C_GameLoading();
                c_gameLoading.value = value;
                world.session.Send(c_gameLoading);
            }
        }

        public async void Exit(Action action)
        {
            if (world.isReplay)
            {
                
            }
            else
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
            SyncViewManager.RemoveAll();

            if (world != null)
            {
                if (!world.isReplay)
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