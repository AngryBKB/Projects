using Framework.Core;
using Framework.Core.Extention;

namespace Examples
{
    public class QuitAppPanel : UIBase
    {
        private XButton cancelBtn;
        private XButton quitBtn;
        private XButton backToLoginBtn;

        protected override void OnInit()
        {
            base.OnInit();
            quitBtn = transform.Find("Btns/QuitBtn").GetComponent<XButton>();
            cancelBtn = transform.Find("Btns/CancelBtn").GetComponent<XButton>();
            backToLoginBtn = transform.Find("Btns/RestartBtn").GetComponent<XButton>();

            quitBtn.AddListener(Game.Instance.QuitGame);
            cancelBtn.AddListener(() => GameEntry.ui.CloseUI(UIType.QuitApp));
            backToLoginBtn.gameObject.SetActive(!GameEntry.procedure.CurrentIs<LoginProcedure>());
            backToLoginBtn.AddListenerAsync(LoginProcedure.ExitTo);
        }

        protected override bool OnEscape()
        {
            return false;
        }
    }
}