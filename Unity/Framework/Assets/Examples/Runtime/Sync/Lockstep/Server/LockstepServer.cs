using System;
using System.Collections.Generic;
using System.Text;
using Framework.Core.Game;
using Framework.ECS;
using Framework.Logger;
using Framework.Pool;
using Newtonsoft.Json;
using UnityEngine;

namespace Examples.Lockstep
{
    public class LockstepServer : Server<LockstepServer>
    {
        private int id = 1;
        private LockstepServerState state;
        private long startTime;
        private readonly List<PlayerLan> players = new List<PlayerLan>();
        private int inputDelay = 1;
        private readonly Dictionary<int, List<UnitCmds>> receivedUnitCmds = new Dictionary<int, List<UnitCmds>>(16);
        private readonly List<FrameCmd> historyCmds = new List<FrameCmd>();

        private int frame;
        private const float DeltaTime = 0.066f;
        private static int PlayerId = 10000;
        private const int MaxPlayerCount = 2;

        public int count
        {
            get
            {
                return players.Count;
            }
        }

        public bool hasPlayer
        {
            get
            {
                return count > 0;
            }
        }

        private void OnEnable()
        {
            NetworkDiscovery.Instance.onReceiveBroadcast += OnReceiveDiscoveryBroadcast;
        }

        public int Login(string playerName, ISession session)
        {
            if (players.Count >= MaxPlayerCount || state != LockstepServerState.Room)
            {
                return 0;
            }
            
            var player = new PlayerLan();
            player.id = PlayerId;
            player.name = playerName;

            if (hasPlayer)
            {
                var s_login = new S_Login();
                var data = new RoomPlayerData {id = player.id, name = player.name};
                s_login.data = data;
                
                foreach (var playerLan in players)
                {
                    if (playerLan.session != null)
                    {
                        playerLan.session.Send(s_login);
                    }
                }
            }
            
            players.Add(player);
            player.session = session;
            if (session is Entity entity)
            {
                entity.AddComponent<PlayerIDComponent>().playerID = PlayerId;
                entity.AddComponent<LockstepSessionComponent>();
            }

            PlayerId += 1;
            return player.id;
        }
        
        public void Quit(int playerId)
        {
            players.RemoveAll(player => player.id == playerId);
            if (hasPlayer)
            {
                var s_quit = new S_Quit();
                s_quit.playerId = playerId;
                
                foreach (var playerLan in players)
                {
                    if (playerLan.session != null)
                    {
                        playerLan.session.Send(s_quit);
                    }
                }
            }
        }
        
        public void CheckState()
        {
            if (count == MaxPlayerCount)
            {
                ServerEnterGame();
            }
        }
        
        private void ServerEnterGame()
        {
            if (state != LockstepServerState.Room)
            {
                return;
            }

            state = LockstepServerState.Loading;
            startTime = DateTime.Now.Ticks;
            Time.fixedDeltaTime = 0.5f;
            
            var s_enterGameLan = new S_EnterGameLan();
            s_enterGameLan.gameData = GetGameData();
            
            foreach (var player in players)
            {
                if (player.session != null)
                {
                    player.session.Send(s_enterGameLan);
                }
            }
        }

        public void EnterGame(GameData gameData)
        {
            LockstepManager.Instance.Enter(gameData, GameMode.MultiPlayer);
            LockstepManager.Instance.SetSession(clientSession);
        }

        public void SetPlayerLoading(PlayerLoadingData data)
        {
            LockstepManager.Instance.world.SetGameLoading(data);
            if (isServer && state == LockstepServerState.Loading && LockstepManager.Instance.world.isAllLoadingComplete)
            {
                StartRunning();
            }
        }

        private void StartRunning()
        {
            state = LockstepServerState.Running;
            var s_startGame = new S_StartGame();
            foreach (var data in players)
            {
                if (data.session != null)
                {
                    data.session.Send(s_startGame);
                }
            }
        }

        protected override void FixedUpdate()
        {
            base.FixedUpdate();
            if (state == LockstepServerState.Loading)
            {
                TickLoading();
            }
            else if (state == LockstepServerState.Running)
            {
                TickGame();
            }
        }

        private void TickLoading()
        {
            var datas = ListPool<PlayerLoadingData>.Get();
            foreach (var playerData in LockstepManager.Instance.world.gamePlayerDatas.Values)
            {
                datas.Add(new PlayerLoadingData(playerData.id, playerData.loadingPercent));
            }

            var s_gameLoadings = new S_GameLoadings();
            s_gameLoadings.datas = datas;
            foreach (var player in players)
            {
                if (player.session != null)
                {
                    player.session.Send(s_gameLoadings);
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
            
            var inputFrame = GetInputFrame();
            if (receivedUnitCmds.TryGetValue(inputFrame, out var list))
            {
                sendCmd.unitCmds = new List<UnitCmds>(list);
                historyCmds.Add(sendCmd);

                receivedUnitCmds.Remove(inputFrame);
                ListPool<UnitCmds>.Release(list);
            }

            var s_stepGame = new S_StepGame()
            {
                cmd = sendCmd,
            };
            
            foreach (var player in players)
            {
                if (player.session != null)
                {
                    player.session.Send(s_stepGame);
                }
            }
        }
        
        public void OnUnitCmd(int f, UnitCmds cmd) {
            var inputFrame = GetInputFrame();
            if (inputFrame <= 0 || f <= inputFrame)
            {
                Log.Warning("ignore cmd:{0}", f);
                return;
            }
            
            if (!receivedUnitCmds.TryGetValue(f, out var list))
            {
                list = ListPool<UnitCmds>.Get();
                receivedUnitCmds.Add(f, list);
            }

            list.Add(cmd);
        }
        
        public RoomData GetRoomData()
        {
            var roomData = new RoomData();
            roomData.id = id;
            roomData.playerDatas = GetPlayerData();

            return roomData;
        }

        private List<RoomPlayerData> GetPlayerData()
        {
            var datas = new List<RoomPlayerData>();
            foreach (var player in players)
            {
                var data = new RoomPlayerData();
                data.id = player.id;
                data.name = player.name;

                datas.Add(data);
            }

            return datas;
        }

        private GameData GetGameData()
        {
            var gameData = new GameData();
            gameData.frame = frame;
            gameData.deltaTime = DeltaTime;
            gameData.seed = (int) startTime;
            var datas = new List<GamePlayerData>(count);
            foreach (var data in players)
            {
                var d = new GamePlayerData();
                d.id = data.id;
                d.name = data.name;
                d.loadingPercent = 0;
                datas.Add(d);
            }
            
            gameData.playerDatas = datas;
            return gameData;
        }
        
        private int GetInputFrame()
        {
            return frame - inputDelay;
        }

        private byte[] OnReceiveDiscoveryBroadcast(NetworkBroadcastData broadcastData)
        {
            var data = new RoomLocalSimpleData();
            data.id = id;
            data.playerNum = players.Count;
            data.maxPlayerNum = MaxPlayerCount;
            data.port = serverPort;

            var json = JsonConvert.SerializeObject(data);
            return Encoding.UTF8.GetBytes(json);
        }
        
        private void OnDisable()
        {
            if (NetworkDiscovery.hasInstance)
            {
                NetworkDiscovery.Instance.onReceiveBroadcast -= OnReceiveDiscoveryBroadcast;
            }
        }
    }
    
    public enum LockstepServerState
    {
        Room,
        Loading,
        Running,
    }
}