using Framework.Core;
using Framework.Core.Game;

namespace Examples
{
    public class GPUDrivenUI : UIBase
    {
        public XButton closeBtn;

        protected override void OnInit()
        {
            closeBtn.AddListener(() => GameContext.procedure.Change<MainProcedure>());
        }
    }
}
