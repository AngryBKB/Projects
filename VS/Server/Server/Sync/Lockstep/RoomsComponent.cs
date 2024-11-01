using System.Collections.Generic;
using Framework.ECS;

namespace Examples.Lockstep
{
    public class RoomsComponent : ComponentBase
    {
        private static int RoomId = 22000;
        private readonly Dictionary<int, Room> rooms = new Dictionary<int, Room>();

        public Room CreateRoom()
        {
            RoomId += 1;
            var room = new Room(RoomId, entity);
            rooms.Add(RoomId, room);
            return room;
        }

        public Room FindRoom(int id)
        {
            rooms.TryGetValue(id, out var room);
            return room;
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