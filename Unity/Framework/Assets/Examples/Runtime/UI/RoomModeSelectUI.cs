using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extension;
using Newtonsoft.Json;
using UnityEngine;
using Framework.Core.Game;
using Framework.Logger;

namespace Examples
{
    public class RoomModeSelectUI : UIBase
    {
        public XButton closeBtn;
        public XButton createRoomBtn;
        public XButton joinRoomBtn;
        public XButton createLocalRoomBtn;
        public XButton joinLocalRoomBtn;
        public XButton clientBtn;
        public XButton replayBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(CloseUI);
            createRoomBtn.AddListenerAsync(CreateRoom);
            joinRoomBtn.AddListener(JoinRoom);
            createLocalRoomBtn.AddListener(CreateLocalRoom);
            joinLocalRoomBtn.AddListener(JoinLocalRoom);
            clientBtn.AddListener(ClientMode);
            replayBtn.AddListener(Replay);
            
#if UNITY_EDITOR
            replayBtn.gameObject.SetActive(true);
#else
            replayBtn.gameObject.SetActive(false);
#endif
        }
        
        private static async UniTaskVoid CreateRoom()
        {
            if (Player.current.session.isEmpty)
            {
                FloatingTextUI.ShowFloatingTextByKey("Server_not_connect");
                return;
            }
            
            var s2c_createRoom = await Player.current.session.Call(new C2S_CreateRoom()) as S2C_CreateRoom;
            RoomManager.Instance.EnterRoom(s2c_createRoom.roomData);
            await GameContext.ui.OpenUI(UIType.Room);
        }
        
        private static void JoinRoom()
        {
            if (Player.current.session.isEmpty)
            {
                FloatingTextUI.ShowFloatingTextByKey("Server_not_connect");
                return;
            }
            
            GameContext.ui.OpenUI(UIType.RoomJoin);
        }

        private static void CreateLocalRoom()
        {
            var session = new LockstepSimulateSession();
            LockstepServer.Instance.StartHost("0.0.0.0", 52222, session);

            var player = Player.current;
            var id = LockstepServer.Instance.Login(player.userName, session);
            player.SetId(id);

            RoomManager.Instance.EnterRoom(LockstepServer.Instance.GetRoomData());
            NetworkDiscoveryLockstep.instance.StartServer();
            GameContext.ui.OpenUI(UIType.Room, true);
        }

        private static void JoinLocalRoom()
        {
            GameContext.ui.OpenUI(UIType.RoomLocalJoin);
        }

        private static void ClientMode()
        {
            var gameData = new GameData();
            gameData.frame = 0;
            gameData.deltaTime = new LFloat(66);
            gameData.seed = (int)Time.realtimeSinceStartup;
            gameData.playerDatas = new List<GamePlayerData>();

            var player = Player.current;
            gameData.playerDatas.Add(new GamePlayerData() { id = player.userID, name = player.userName });

            LockstepManager.Instance.Enter(gameData, GameMode.SinglePlayer);
        }

        private static void Replay()
        {
            const string path = @"E:\Projects\Projects\VS\Server\Server\bin\Debug\net5.0\Files\Lockstep\2024_11_21_12_52_34.json";
            var json = IOUtility.ReadAllText(path);
            if (json == null)
            {
                Log.ErrorFormat("not exist test file:{0}", path);
                return;
            }
            
            var gameData = JsonConvert.DeserializeObject<GameData>(json);
            LockstepManager.Instance.Enter(gameData, GameMode.Replay);
        }
    }
}