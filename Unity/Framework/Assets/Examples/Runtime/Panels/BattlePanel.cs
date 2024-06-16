using Framework.Core;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class BattlePanel : UIBase
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(() => GameEntry.procedure.Change<MainProcedure>());
        }
    }
}