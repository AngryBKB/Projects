using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class QuitAppPanel : Panel
    {
        private XButton cancelBtn;
        private XButton quitBtn;
        private XButton restartBtn;

        protected override void OnInit()
        {
            base.OnInit();
            quitBtn = transform.Find("QuitBtn").GetComponent<XButton>();
            cancelBtn = transform.Find("CancelBtn").GetComponent<XButton>();
            restartBtn = transform.Find("RestartBtn").GetComponent<XButton>();

            quitBtn.AddListener(Game.Instance.QuitGame);
            cancelBtn.AddListener(() => GameEntry.ui.CloseUI(UIType.QuitApp));
            restartBtn.AddListener(() =>
            {
                Game.Instance.RestartGame();
                GameEntry.scene.LoadScene<LoginScene>().Forget();
            });
        }

        protected override bool OnEscape()
        {
            return false;
        }
    }
}