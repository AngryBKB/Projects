using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Core;
using Framework.Core.Game;

namespace Examples.Lockstep
{
    public class RoomManager : GameDatabase<RoomManager>
    {
        private int id;
        private int homeowner;
        private string ip;
        private int port;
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

        public override async Task PullData()
        {
            
            var c2s_getRoom = new C2S_GetRoom();
            var s2c_getRoom = await Player.current.session.Call(c2s_getRoom) as S2C_GetRoom;
            if (s2c_getRoom.IsSuccess())
            {
                ip = s2c_getRoom.ip;
                port = s2c_getRoom.port;
                EnterRoom(s2c_getRoom.roomData);
            }
        }

        public bool CheckEnterGame()
        {
            if (!string.IsNullOrEmpty(ip) && port > 0)
            {
                LockstepManager.Instance.Connect(ip, port);
                return true;
            }

            return false;
        }
        
        public void EnterRoom(RoomData roomData)
        {
            id = roomData.id;
            homeowner = roomData.homeowner;
            datas.AddRange(roomData.playerDatas);
        }

        public void ApplySnapshot(S_RoomSnapshot snapshot)
        {
            Clear();
            if (snapshot == null || !snapshot.inRoom)
            {
                GameApplication.eventBus.Publish(new ExampleRoomPlayerEnterEvent());
                return;
            }

            id = snapshot.roomData.id;
            homeowner = snapshot.roomData.homeowner;
            if (snapshot.roomData.playerDatas != null)
            {
                datas.AddRange(snapshot.roomData.playerDatas);
            }

            if (snapshot.inGame)
            {
                ip = snapshot.ip;
                port = snapshot.port;
            }

            GameApplication.eventBus.Publish(new ExampleRoomPlayerEnterEvent());
            GameApplication.eventBus.Publish(new ExampleSetHomeownerEvent());
        }

        public void OnPlayerEnter(RoomPlayerData data)
        {
            datas.Add(data);
            GameApplication.eventBus.Publish(new ExampleRoomPlayerEnterEvent());
        }

        public void OnPlayerLeave(int playerId)
        {
            datas.RemoveAll(data => data.id == playerId);
            if (datas.Count == 0)
            {
                id = 0;
            }
            
            GameApplication.eventBus.Publish(new ExampleRoomPlayerLeaveEvent());
        }

        public void OnSetHomeowner(int newHomeowner)
        {
            homeowner = newHomeowner;
            GameApplication.eventBus.Publish(new ExampleSetHomeownerEvent());
        }

        public List<RoomPlayerData> GetPlayerDatas()
        {
            return datas;
        }

        public void Clear()
        {
            id = 0;
            homeowner = 0;
            ip = null;
            port = 0;
            datas.Clear();
        }
        
        public override void ClearData()
        {
            Clear();
        }

        public override void Dispose()
        {
            Clear();
            base.Dispose();
        }
    }
}