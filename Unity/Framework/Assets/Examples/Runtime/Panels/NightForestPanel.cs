using Framework.Core;

namespace Examples
{
    public class NightForestPanel : UIBase
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(() => GameEntry.procedure.Change<MainProcedure>());
        }
    }
}