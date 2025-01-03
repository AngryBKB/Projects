using Framework.Core;
using Framework.Core.Game;

namespace Examples
{
    public class LobbyUI : UIBase
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(LobbyProcedure.LeaveLobby);
        }
    }
}