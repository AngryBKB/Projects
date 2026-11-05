using System.Collections.Generic;
using Framework.Core.Game;
using Framework.Network;
using Framework.EntityComponent;

namespace Examples.Lockstep
{
    public class Room : Entity
    {
        public readonly int id;
        private int homeowner;
        public RoomState state { get; private set; }
        private RoomNetworkComponent networkComponent;
        public LockstepWorld world { get; private set; }
        
        public readonly List<Player> players = new List<Player>();

        public bool isInGame
        {
            get
            {
                return state == RoomState.Game;
            }
        }
        
        public const int MaxPlayer = 4;
        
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

        public Room(int id, Entity parent) : base(nameof(Room) + id, parent)
        {
            this.id = id;
            state = RoomState.Prepare;
        }

        public bool AddPlayer(Player player)
        {
            if (players.Contains(player) || count >= MaxPlayer)
            {
                return false;
            }

            if (hasPlayer)
            {
                var s_enterRoom = new S_EnterRoom();
                var data = new RoomPlayerData {id = player.userID, name = player.userName};
                s_enterRoom.data = data;

                Broadcast(s_enterRoom);
            }
            
            players.Add(player);
            return true;
        }

        public void SetHomeowner(int owner)
        {
            homeowner = owner;
            if (hasPlayer)
            {
                var s_setHomeowner = new S_SetHomeowner { id = homeowner };
                Broadcast(s_setHomeowner);
            }
        }

        public bool RemovePlayer(Player player, bool force = false)
        {
            if (!force && state == RoomState.Game)
            {
                return false;
            }
            
            if (players.Remove(player))
            {
                if (hasPlayer)
                {
                    if (player.userID == homeowner)
                    {
                        SetHomeowner(players[0].userID);
                    }

                    var s_leaveRoom = new S_LeaveRoom { id = player.userID };
                    Broadcast(s_leaveRoom);
                }
            }

            return true;
        }

        public bool PlayerEnterGame(Session session, int userId)
        {
            var player = players.Find(p => p.userID == userId);
            if (player != null)
            {
                world.PlayerEnterGame(session, userId);
                return true;
            }

            return false;
        }

        public void Broadcast(IMessage message)
        {
            foreach (var p in players)
            {
                p.session.Send(message);
            }
        }

        public GameData GetGameData()
        {
            return world.GetGameData();
        }

        public List<RoomPlayerData> GetPlayerData()
        {
            var datas = new List<RoomPlayerData>();
            foreach (var player in players)
            {
                var data = new RoomPlayerData();
                data.id = player.userID;
                data.name = player.userName;

                datas.Add(data);
            }

            return datas;
        }

        public void CheckState()
        {
            if (count == MaxPlayer)
            {
                EnterGame();
            }
        }
        
        public void EnterGame()
        {
            if (state != RoomState.Prepare)
            {
                return;
            }

            state = RoomState.Game;
            networkComponent = AddComponent<RoomNetworkComponent>();
            world = new LockstepWorld(this);
            world.SetPlayersFrom(players);
            world.StartGame();

            var s_EnterGame = new S_EnterGame();
            s_EnterGame.ip = networkComponent.ip;
            s_EnterGame.port = networkComponent.port;
            Broadcast(s_EnterGame);
        }

        public (string, int) GetIpPort()
        {
            if (isInGame && networkComponent != null)
            {
                return (networkComponent.ip, networkComponent.port);
            }
            
            return (null, 0);
        }

        public RoomData GetRoomData()
        {
            var roomData = new RoomData() { id = id, homeowner = homeowner, playerDatas = GetPlayerData(), };
            return roomData;
        }

        public S_RoomSnapshot CreateSnapshot()
        {
            var endpoint = GetIpPort();
            return new S_RoomSnapshot
            {
                inRoom = true,
                roomData = GetRoomData(),
                inGame = isInGame,
                ip = endpoint.Item1,
                port = endpoint.Item2
            };
        }
    }

    public enum RoomState
    {
        Prepare,
        Game,
    }
}