using System;
using Framework.Core;
using Framework.Core.Extention;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class LockstepManager
    {
        public static readonly LockstepManager instance = new LockstepManager();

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

        public void Enter(GameData gameData)
        {
            world.Enter(gameData);
        }

        public void Init()
        {
            world.Init();
        }

        public void TryStart()
        {
            if (world.serverFrame > 0)
            {
                Start();
            }
        }
        
        public void Start()
        {
            GameEntry.ui.CloseUI(UIType.LockstepLoading, true);
            world.Start();
        }

        public void Tick(FrameCmd cmd)
        {
            world.TickGame(cmd);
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
            var c2s_exitGame = new C2S_ExitGame();
            await world.session.Call(c2s_exitGame);
            if (action != null)
            {
                action();
            }
        }

        public void Dispose()
        {
            SyncViewManager.RemoveAll();

            if (world != null)
            {
                world.session.Close();
                ObjectBase.Destroy(world);
                world = null;
            }
        }
    }
}