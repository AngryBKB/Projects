using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extention;
using Newtonsoft.Json;

namespace Examples
{
    public class RoomModeSelectUI : UIBase
    {
        public XButton closeBtn;
        public XButton createRoomBtn;
        public XButton joinRoomBtn;
        public XButton replayBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(CloseUI);
            createRoomBtn.AddListenerAsync(CreateRoom);
            joinRoomBtn.AddListener(JoinRoom);
            replayBtn.AddListener(Replay);
            
#if UNITY_EDITOR
            replayBtn.gameObject.SetActive(true);
#else
            replayBtn.gameObject.SetActive(false);
#endif
        }
        
        private static async UniTaskVoid CreateRoom()
        {
            var s2c_createRoom = await Player.current.session.Call(new C2S_CreateRoom()) as S2C_CreateRoom;
            RoomManager.Instance.EnterRoom(s2c_createRoom.roomData);
            await GameEntry.ui.OpenUI(UIType.Room);
        }

        private static void JoinRoom()
        {
            GameEntry.ui.OpenUI(UIType.RoomJoin);
        }

        private static void Replay()
        {
            const string path = @"E:\Projects\Projects\VS\Server\Server\bin\Debug\net5.0\Files\Lockstep\2024_11_21_12_52_34.json";
            var json = IOUtility.ReadAllText(path);
            var gameData = JsonConvert.DeserializeObject<GameData>(json);

            // var temp = false;
            // var ids = new HashSet<int>();
            // foreach (var cmds in gameData.cmds)
            // {
            //     var list = cmds.unitCmds;
            //     ids.Clear();
            //     for (var i = 0; i < list.Count; i++)
            //     {
            //         var unitCmd = list[i];
            //         if (!ids.Contains(unitCmd.id))
            //         {
            //             ids.Add(unitCmd.id);
            //         }
            //         else
            //         {
            //             temp = true;
            //             list.RemoveAt(i);
            //             i -= 1;
            //         }
            //     }
            // }
            //
            // if (temp)
            // {
            //     json = JsonConvert.SerializeObject(gameData);
            //     IOUtility.WriteAllText(path, json);
            // }
            
            LockstepManager.Instance.Replay(gameData);
        }
    }
}