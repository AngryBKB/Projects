using Framework.Core;
using Framework.Extention;

namespace Examples
{
    public class QuitAppPanel : UI
    {
        private XButton cancelBtn;
        private XButton quitBtn;
        private XButton backToLoginBtn;

        protected override void OnInit()
        {
            base.OnInit();
            quitBtn = transform.Find("QuitBtn").GetComponent<XButton>();
            cancelBtn = transform.Find("CancelBtn").GetComponent<XButton>();
            backToLoginBtn = transform.Find("RestartBtn").GetComponent<XButton>();

            quitBtn.AddListener(Game.Instance.QuitGame);
            cancelBtn.AddListener(() => GameEntry.ui.CloseUI(UIType.QuitApp));
            backToLoginBtn.AddListener(() =>
            {
                GameEntry.procedure.Change<LoginProcedure>();
            });
        }

        protected override bool OnEscape()
        {
            return false;
        }
    }
}