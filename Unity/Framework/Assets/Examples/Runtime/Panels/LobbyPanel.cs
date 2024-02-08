using Framework.Core;

namespace Examples
{
    public class LobbyPanel : UI
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(LobbyProcedure.LeaveLobby);
        }
    }
}