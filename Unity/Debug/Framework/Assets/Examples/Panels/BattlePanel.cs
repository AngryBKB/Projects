using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class BattlePanel : Panel
    {
        public XButton closeBtn;
        
        protected override void OnInit()
        {
            closeBtn.AddListener(() => SceneManager.Instance.LoadScene<MainScene>().Forget());
        }
    }
}