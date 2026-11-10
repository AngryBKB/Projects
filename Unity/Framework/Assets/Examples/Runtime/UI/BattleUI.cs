using Framework.Core;
using Framework.Core.Game;

namespace Examples
{
    public class BattleUI : UIBase
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(() => GameContext.procedure.Change<MainProcedure>());
        }
    }
}