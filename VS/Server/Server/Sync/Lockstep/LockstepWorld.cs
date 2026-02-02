using System.Collections.Generic;
using Framework.Network;
using Framework.ECS;
using Framework.Logger;
using Framework.Pool;
using Newtonsoft.Json;

namespace Examples.Lockstep
{
    public class LockstepWorld : SyncWorld
    {
        public int frame { get; private set; }
        public int seed { get; private set; }
        public double startTime { get; private set; }
        private FixedUpdate fixedUpdate;
        private readonly Dictionary<int, LockstepPlayerData> playerDatas = new Dictionary<int, LockstepPlayerData>();
        private readonly FrameCmd frameCmd = new FrameCmd() { unitCmds = new List<UnitCmds>()};
        private readonly List<FrameCmd> historyCmds = new List<FrameCmd>();
        public const float deltaTime = 0.066f;
        
        public LockstepWorld(Entity parent) : base(nameof(LockstepWorld), parent)
        {
            frame = 0;
            startTime = Time.time;
            seed = (int) startTime;
            AddComponent<LockstepComponent>();
        }

        public void SetPlayersFrom(List<Player> players)
        {
            var count = players.Count;
            for (var i = 0; i < count; i++)
            {
                var data = new LockstepPlayerData();
                data.player = players[i];;
                data.pos = i;
                data.loadingPercent = 0;
                playerDatas.Add(data.player.userID, data);
            }
        }

        public void PlayerEnterGame(Session session, int userId)
        {
            var player = playerDatas[userId];
            player.isConnect = true;
            player.session = session;

            var playerIdComponent = session.AddComponent<PlayerIDComponent>();
            playerIdComponent.playerID = player.player.userID;

            session.AddComponent<RoomPlayerSessionComponent>();
        }

        public void PlayerLeaveGame(int userId)
        {
            if (playerDatas.TryGetValue(userId, out var playerData))
            {
                playerData.isConnect = false;
                playerData.loadingPercent = 0;

                var sessionComponent = playerData.session.GetComponent<RoomPlayerSessionComponent>();
                if (sessionComponent != null)
                {
                    sessionComponent.Dispose();
                    Destroy(sessionComponent);
                }
                
                playerData.session = null;
            }
        }

        public void SetPlayerLoading(int userId, float value)
        {
            if (playerDatas.TryGetValue(userId, out var playerData))
            {
                if (playerData.loadingPercent >= 1)
                {
                    return;
                }
                
                playerData.loadingPercent = value;
                
                foreach (var data in playerDatas.Values)
                {
                    if (data.loadingPercent < 1)
                    {
                        return;
                    }
                }
                
                StartRunning();
            }
        }
        
        public void StartGame()
        {
            fixedUpdate = new FixedUpdate(0.5f);
            fixedUpdate.onTick += Step;
        }

        private void StartRunning()
        {
            if (state == WorldState.Running)
            {
                return;
            }

            fixedUpdate.SetDeltaTime(deltaTime, true);
            state = WorldState.Running;

            var s_startGame = new S_StartGame();
            foreach (var data in playerDatas.Values)
            {
                data.loadingPercent = 1;
                if (data.isConnect)
                {
                    data.session.Send(s_startGame);
                }
            }
        }

        public void Update()
        {
            fixedUpdate.Update();
        }

        private void Step(float _)
        {
            if (state == WorldState.Loading)
            {
                TickLoading();
            }
            else if (state == WorldState.Running)
            {
                TickGame();
            }
        }

        private void TickLoading()
        {
            var datas = ListPool<PlayerLoadingData>.Get();
            foreach (var playerData in playerDatas.Values)
            {
                datas.Add(new PlayerLoadingData(playerData.player.userID, playerData.loadingPercent));
            }

            var s_gameLoadings = new S_GameLoadings();
            s_gameLoadings.datas = datas;
            foreach (var playerData in playerDatas.Values)
            {
                if (playerData.isConnect)
                {
                    playerData.session.Send(s_gameLoadings);
                }
            }

            ListPool<PlayerLoadingData>.Release(datas);
        }

        private void TickGame()
        {
            frame += 1;
            var sendCmd = new FrameCmd
            {
                frame = frame,
            };
            
            var count = frameCmd.unitCmds.Count;
            if (count > 0)
            {
                sendCmd.unitCmds = new List<UnitCmds>(frameCmd.unitCmds);
            }

            if (sendCmd.HasAnyCmd())
            {
                historyCmds.Add(sendCmd);
            }

            var s_stepGame = new S_StepGame()
            {
                cmd = sendCmd,
            };

            foreach (var playerData in playerDatas.Values)
            {
                if (playerData.isConnect)
                {
                    playerData.session.Send(s_stepGame);
                }
            }
    
            frameCmd.Clear();

            if (historyCmds.Count > 0 && historyCmds.Count % 100 == 0)
            {
                var gameData = GetGameData();
                var json = JsonConvert.SerializeObject(gameData);
                var fileName = string.Format("Lockstep/{0:yyyy_MM_dd_HH_mm_ss}.json", Time.dt19700101.AddSeconds(startTime + 3600 * 8));
                var path = FileHelper.GetFilePath(fileName);
                System.IO.File.WriteAllText(path, json);
            }
        }

        public void OnUnitCmd(int f, UnitCmds unitCmds) {
            var t = frame + 1;
            if (f == t)
            {
                frameCmd.unitCmds.Add(unitCmds);
            }
            else if (f < t)
            {
                if (t - f <= 3) {
                    frameCmd.unitCmds.Add(unitCmds);
                    Log.ErrorFormat("correct cmd: {0}, {1}", f, t);
                }
                else
                {
                    Log.ErrorFormat("ignore cmd: {0}, {1}", f, t);
                }
            }
            else
            {
                Log.ErrorFormat("ignore cmd: {0}, {1}", f, t);
            }
        }

        public GameData GetGameData()
        {
            var gameData = new GameData();
            gameData.frame = frame;
            gameData.deltaTime = deltaTime;
            gameData.seed = seed;
            var datas = new List<GamePlayerData>(playerDatas.Count);
            foreach (var data in playerDatas.Values)
            {
                var d = new GamePlayerData();
                d.id = data.player.userID;
                d.name = data.player.userName;
                d.pos = data.pos;
                d.loadingPercent = data.loadingPercent;
                datas.Add(d);
            }

            gameData.playerDatas = datas;
            gameData.cmds = historyCmds;

            return gameData;
        }
    }

    public class LockstepPlayerData
    {
        public Player player;
        public int pos;
        public bool isConnect;
        public float loadingPercent;
        public Session session;
    }

    public class LockstepComponent : ComponentBase, IAwakeSystem, IUpdateSystem
    {
        private LockstepWorld world;

        public void Awake()
        {
            world = (LockstepWorld) entity;
        }

        public void Update()
        {
            world.Update();
        }
    }
}