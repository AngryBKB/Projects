using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extention;

namespace Examples
{
    public class RoomModeSelectUI : UIBase
    {
        public XButton closeBtn;
        public XButton createRoom;
        public XButton joinRoom;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(CloseUI);
            createRoom.AddListenerAsync(CreateRoom);
            joinRoom.AddListener(JoinRoom);
        }
        
        private async UniTaskVoid CreateRoom()
        {
            var s2c_createRoom = await Player.current.session.Call(new C2S_CreateRoom()) as S2C_CreateRoom;
            RoomManager.Instance.EnterRoom(s2c_createRoom.roomData);
            await GameEntry.ui.OpenUI(UIType.Room);
        }

        private void JoinRoom()
        {
            GameEntry.ui.OpenUI(UIType.RoomJoin);
        }
    }
}