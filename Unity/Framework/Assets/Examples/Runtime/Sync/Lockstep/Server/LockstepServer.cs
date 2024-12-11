using System;
using System.Collections.Generic;
using System.Text;
using Framework.Core;
using Framework.Logger;
using Framework.Pool;
using Newtonsoft.Json;
using UnityEngine;

namespace Examples.Lockstep
{
    public class LockstepServer : Server<LockstepServer>
    {
        private int id = 1;
        private int maxPlayerCount = 2;
        public LockstepServerState state { get; private set; }
        private readonly List<PlayerLan> players = new List<PlayerLan>();
        public readonly GameEvent<Enum> events = new GameEvent<Enum>();

        private readonly List<UnitCmds> unitCmdss = new List<UnitCmds>();
        private readonly List<FrameCmd> historyCmds = new List<FrameCmd>();
        public LockstepWorld world { get; private set; }

        private const float deltaTime = 0.066f;
        private static int PlayerId = 10000;
        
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

        protected override void Awake()
        {
            base.Awake();
            NetworkDiscovery.Instance.onReceiveBroadcast += Instance.OnReceiveDiscoveryBroadcast;
        }

        public int Login(string playerName, Session session = null)
        {
            if (players.Count >= maxPlayerCount || state != LockstepServerState.Room)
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
            
            AddPlayer(player);
            player.session = session;
            if (session != null)
            {
                session.AddComponent<PlayerIDComponent>().playerID = PlayerId;
                session.AddComponent<LockstepSessionComponent>();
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
            
            events.Dispatch(LockstepServerEvent.OnRemovePlayer, playerId);
        }

        private void AddPlayer(PlayerLan player)
        {
            players.Add(player);
            events.Dispatch(LockstepServerEvent.OnAddPlayer, player);
        }

        public void CheckState()
        {
            if (count == maxPlayerCount)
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
            
            var gameData = new GameData();
            gameData.frame = 0;
            gameData.deltaTime = deltaTime;
            gameData.seed = (int)DateTime.Now.Ticks;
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
            EnterGame(gameData);

            var s_enterGameLan = new S_EnterGameLan();
            s_enterGameLan.gameData = gameData;
            
            foreach (var player in players)
            {
                if (player.session != null)
                {
                    player.session.Send(s_enterGameLan);
                }
            }
            
            events.Dispatch(LockstepServerEvent.EnterGame);
        }

        public void ClientEnterGame(GameData gameData)
        {
            EnterGame(gameData);
        }

        public void ClientStartGame()
        {
            world.Start();
        }
        
        private void EnterGame(GameData gameData)
        {
            world = new LockstepWorld(gameData, GameMode.MultiPlayer);
            Time.fixedDeltaTime = 0.5f;
        }

        public void SetPlayerLoading(PlayerLoadingData data)
        {
            world.SetGameLoading(data);
            if (isServer && world.isAllLoadingComplete)
            {
                StartRunning();
            }
        }

        private void StartRunning()
        {
            if (state != LockstepServerState.Running)
            {
                return;
            }

            Time.fixedDeltaTime = world.deltaTime;
            state = LockstepServerState.Running;
            world.Start();

            var s_startGameLan = new S_StartGameLan();
            foreach (var data in players)
            {
                if (data.session != null)
                {
                    data.session.Send(s_startGameLan);
                }
            }
            
            events.Dispatch(LockstepServerEvent.StartGame);
        }
        
        public void Send(IMessage message)
        {
            if (isServer)
            {
                events.Dispatch(LockstepServerEvent.OnServerSendMessage, message);
            }
            else
            {
                if (clientSession != null)
                {
                    clientSession.Send(message);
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
            foreach (var playerData in world.gamePlayerDatas.Values)
            {
                datas.Add(new PlayerLoadingData(playerData.id, playerData.loadingPercent));
            }

            var s_gameLoadingsLan = new S_GameLoadingsLan();
            s_gameLoadingsLan.datas = datas;
            foreach (var player in players)
            {
                if (player.session != null)
                {
                    player.session.Send(s_gameLoadingsLan);
                }
            }

            ListPool<PlayerLoadingData>.Release(datas);
            
            events.Dispatch(LockstepServerEvent.TickLoading);
        }

        private void TickGame()
        {
            var frame = world.frame + 1;
            var sendCmd = new FrameCmd
            {
                frame = frame,
            };
            
            if (unitCmdss.Count > 0)
            {
                sendCmd.unitCmds = new List<UnitCmds>(unitCmdss);
            }

            if (sendCmd.HasAnyCmd())
            {
                historyCmds.Add(sendCmd);
            }

            var s_stepGameLan = new S_StepGameLan()
            {
                cmd = sendCmd,
            };

            world.Step(sendCmd);
            foreach (var player in players)
            {
                if (player.session != null)
                {
                    player.session.Send(s_stepGameLan);
                }
            }
    
            unitCmdss.Clear();
            
            events.Dispatch(LockstepServerEvent.TickGame);
        }
        
        public void OnUnitCmd(int f, UnitCmds unitCmds) {
            var t = world.frame + 1;
            if (f == t)
            {
                unitCmdss.Add(unitCmds);
            }
            else if (f < t)
            {
                if (t - f <= 3) {
                    unitCmdss.Add(unitCmds);
                    Log.Error("correct cmd: {0}, {1}", f, t);
                }
                else
                {
                    Log.Error("ignore cmd: {0}, {1}", f, t);
                }
            }
            else
            {
                Log.Error("ignore cmd: {0}, {1}", f, t);
            }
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

        public byte[] OnReceiveDiscoveryBroadcast(NetworkBroadcastData broadcastData)
        {
            var data = new RoomLocalSimpleData();
            data.id = id;
            data.playerNum = players.Count;
            data.maxPlayerNum = maxPlayerCount;
            data.port = serverPort;

            var json = JsonConvert.SerializeObject(data);
            return Encoding.UTF8.GetBytes(json);
        }
    }
    
    public enum LockstepServerState
    {
        Room,
        Loading,
        Running,
    }
}