using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class BattlePanel : UI
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(() => GameEntry.procedure.Change<MainProcedure>());
        }
    }
}