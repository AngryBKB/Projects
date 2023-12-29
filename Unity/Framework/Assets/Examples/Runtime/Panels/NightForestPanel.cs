using Framework.Core;

namespace Examples
{
    public class NightForestPanel : UI
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            //closeBtn.AddListener(() => GameEntry.procedure.Change<MainProcedure>());
            closeBtn.AddListener(RoomProcedure.LeaveRoom);
        }
    }
}