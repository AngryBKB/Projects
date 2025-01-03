using Framework.Core;
using Framework.Core.Extention;
using Framework.Core.Game;

namespace Examples
{
    public class QuitAppUI : UIBase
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

            quitBtn.AddListener(GameApplication.TryQuitGame);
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