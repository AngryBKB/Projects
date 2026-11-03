using System.Collections.Generic;
using Framework.EntityComponent;

namespace Examples.Lockstep
{
    public class RoomsComponent : ComponentBase
    {
        private static int RoomId = 22000;
        private readonly Dictionary<int, Room> rooms = new Dictionary<int, Room>();
        private readonly Dictionary<int, int> playerIdMap = new Dictionary<int, int>();

        public Room CreateRoom(int homeowner)
        {
            RoomId += 1;
            var room = new Room(RoomId, entity);
            room.SetHomeowner(homeowner);
            rooms.Add(RoomId, room);
            return room;
        }

        public Room FindRoom(int id)
        {
            rooms.TryGetValue(id, out var room);
            return room;
        }

        public Room OnPlayerCreateRoom(Player player)
        {
            var userId = player.userID;
            if (!playerIdMap.ContainsKey(userId))
            {
                var room = CreateRoom(userId);
                room.AddPlayer(player);
                playerIdMap[userId] = room.id;
                
                var roomComponent = GetPlayerRoomComponent(player);
                roomComponent.room = room;
                return room;
            }
            
            return null;
        }

        public Room OnPlayerEnterRoom(Player player, int roomId)
        {
            var userId = player.userID;
            if (!playerIdMap.ContainsKey(userId) && rooms.TryGetValue(roomId, out var room))
            {
                if (room.AddPlayer(player))
                {
                    playerIdMap[userId] = room.id;
                    var roomComponent = GetPlayerRoomComponent(player);
                    roomComponent.room = room;
                    return room;
                }
            }

            return null;
        }

        public bool OnPlayerLeaveRoom(Player player, bool force = false)
        {
            var userId = player.userID;
            if (playerIdMap.TryGetValue(userId, out var roomId) && rooms.TryGetValue(roomId, out var room))
            {
                var valid = room.RemovePlayer(player, force);
                if (valid)
                {
                    playerIdMap.Remove(userId);
                    
                    var roomComponent = player.GetComponent<RoomComponent>();
                    if (roomComponent != null)
                    {
                        roomComponent.room = null;
                    }

                    if (!room.hasPlayer)
                    {
                        RemoveRoom(room.id);
                    }
                }

                return valid;
            }

            return false;
        }
        
        public Room FindRoomByPlayerId(int id)
        {
            if (playerIdMap.TryGetValue(id, out var roomId))
            {
                return rooms[roomId];
            }

            return null;
        }

        public void RemoveRoom(int id)
        {
            if (rooms.TryGetValue(id, out var room))
            {
                rooms.Remove(id);
                Destroy(room);
            }
        }

        public void GetRoomSimpleDatas(List<RoomSimpleData> outDatas)
        {
            foreach (var room in rooms.Values)
            {
                var simpleData = new RoomSimpleData();
                simpleData.id = room.id;
                simpleData.playerNum = room.count;
                simpleData.maxPlayerNum = Room.MaxPlayer;
                outDatas.Add(simpleData);
            }
        }

        public static RoomComponent GetPlayerRoomComponent(Player player)
        {
            var roomComponent = player.GetComponent<RoomComponent>();
            if (roomComponent == null)
            {
                roomComponent = player.AddComponent<RoomComponent>();
            }

            return roomComponent;
        }
    }
}