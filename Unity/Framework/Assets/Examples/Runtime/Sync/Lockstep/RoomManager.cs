using System.Collections.Generic;
using Framework.Core;

namespace Examples.Lockstep
{
    public class RoomManager : Singleton<RoomManager>
    {
        private int id;
        private int homeowner;
        private readonly List<RoomPlayerData> datas = new List<RoomPlayerData>();

        public bool isHomeowner
        {
            get
            {
                return homeowner == Player.current.userID;
            }
        }

        public bool hasRoom
        {
            get
            {
                return id > 0;
            }
        }
        
        public void EnterRoom(RoomData roomData)
        {
            id = roomData.id;
            homeowner = roomData.homeowner;
            datas.AddRange(roomData.playerDatas);
        }

        public void OnPlayerEnter(RoomPlayerData data)
        {
            datas.Add(data);
            GameApplication.events.Dispatch(ExampleEventType.OnRoomPlayerEnter);
        }

        public void OnPlayerLeave(int playerId)
        {
            datas.RemoveAll(data => data.id == playerId);
            if (datas.Count == 0)
            {
                id = 0;
            }
            
            GameApplication.events.Dispatch(ExampleEventType.OnRoomPlayerLeave);
        }

        public void OnSetHomeowner(int newHomeowner)
        {
            homeowner = newHomeowner;
            GameApplication.events.Dispatch(ExampleEventType.OnSetHomeowner);
        }

        public List<RoomPlayerData> GetPlayerDatas()
        {
            return datas;
        }

        public void Clear()
        {
            id = 0;
            datas.Clear();
        }

        public override void Dispose()
        {
            Clear();
            base.Dispose();
        }
    }
}