using Cysharp.Threading.Tasks;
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
            quitBtn = transform.Find("Btns/QuitBtn").GetComponent<XButton>();
            cancelBtn = transform.Find("Btns/CancelBtn").GetComponent<XButton>();
            backToLoginBtn = transform.Find("Btns/RestartBtn").GetComponent<XButton>();

            quitBtn.AddListener(Game.Instance.QuitGame);
            cancelBtn.AddListener(() => GameEntry.ui.CloseUI(UIType.QuitApp));
            backToLoginBtn.gameObject.SetActive(!GameEntry.procedure.CurrentIs<LoginProcedure>());
            backToLoginBtn.AddListenerAsync(async () =>
            {
                await GameEntry.procedure.Change<ExitProcedure>();
                await GameEntry.procedure.Change<LoginProcedure>();
            });
        }

        protected override bool OnEscape()
        {
            return false;
        }
    }
}