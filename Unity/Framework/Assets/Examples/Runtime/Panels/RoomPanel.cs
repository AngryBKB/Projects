using Examples.Lockstep;
using Framework.Core;

namespace Examples
{
    public class RoomPanel : UIBase
    {
        public XButton closeBtn;
        public XText frameTxt;

        private Room room;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(RoomProcedure.LeaveRoom);

            room = Player.current.GetChild<Room>();
        }

        private void Update()
        {
            frameTxt.text = StringUtility.ToString(room.frame);
        }
    }
}