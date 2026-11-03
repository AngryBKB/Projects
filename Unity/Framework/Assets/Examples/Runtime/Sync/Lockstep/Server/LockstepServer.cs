using System;
using System.Collections.Generic;
using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Hash;
using Framework.Logger;
using Framework.Pool;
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
        private LockstepTicker ticker;
        private static int playerId = 10000;
        private const int MaxPlayerCount = 4;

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

        protected override void Init()
        {
            base.Init();
            ticker = new LockstepTicker();
            ticker.onTick += OnTick;
            ticker.SetDeltaTime(DeltaTime);
        }

        public int Login(string playerName, ISession session)
        {
            if (players.Count >= MaxPlayerCount || state != LockstepServerState.Room)
            {
                return 0;
            }

            var player = new PlayerLan();
            player.id = playerId;
            player.name = playerName;

            if (hasPlayer)
            {
                var s_enterRoom = new S_EnterRoom();
                var data = new RoomPlayerData { id = player.id, name = player.name };
                s_enterRoom.data = data;

                Broadcast(s_enterRoom);
            }

            players.Add(player);
            player.session = session;
            session.AddComponent<PlayerIDComponent>().playerID = playerId;
            session.AddComponent<LockstepSessionComponent>();

            playerId += 1;
            return player.id;
        }
        
        public void OnLeaveRoom(int playerId)
        {
            if (state == LockstepServerState.Room)
            {
                var removedCount = players.RemoveAll(player => player.id == playerId);
                if (removedCount > 0 && hasPlayer)
                {
                    var s_leaveRoom = new S_LeaveRoom();
                    s_leaveRoom.id = playerId;

                    Broadcast(s_leaveRoom);
                }
            }
            else
            {
                foreach (var playerLan in players)
                {
                    if (playerLan.id == playerId)
                    {
                        playerLan.session = null;
                    }
                }
            }
        }

        public void Broadcast(IMessage message)
        {
            foreach (var playerLan in players)
            {
                if (playerLan.session != null)
                {
                    playerLan.session.Send(message);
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
        
        public void ServerEnterGame()
        {
            if (state != LockstepServerState.Room)
            {
                return;
            }

            state = LockstepServerState.Loading;
            startTime = DateTime.Now.Ticks;
            ticker.StartTicking();
            
            var s_enterGameLan = new S_EnterGameLan();
            s_enterGameLan.gameData = GetGameData();
            Broadcast(s_enterGameLan);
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
            ticker.ResetTime();
            
            var s_startGame = new S_StartGame();
            Broadcast(s_startGame);
        }

        private void Update()
        {
            ticker.Update(Time.unscaledDeltaTime);
        }

        private void OnTick()
        {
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
            Broadcast(s_gameLoadings);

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
            
            Broadcast(s_stepGame);
        }
        
        public void OnUnitCmd(int f, UnitCmds cmd) {
            var inputFrame = GetInputFrame();
            if (inputFrame <= 0 || f <= inputFrame)
            {
                Log.WarningFormat("ignore cmd:{0}", f);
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
            roomData.homeowner = clientSession.GetComponent<PlayerIDComponent>().playerID;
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
            gameData.seed = HashUtility.Hash32(startTime);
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

        public void GetRoomLocalSimpleData(ref RoomLocalSimpleData data)
        {
            data.id = id;
            data.playerNum = players.Count;
            data.maxPlayerNum = MaxPlayerCount;
            data.port = serverPort;
        }
        
        public override void Dispose()
        {
            ticker.onTick -= OnTick;
            ticker.StopTicking();
            ticker = null;
            
            base.Dispose();
        }
    }
    
    public enum LockstepServerState
    {
        Room,
        Loading,
        Running,
    }
}