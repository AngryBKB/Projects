using Framework.Core;

namespace Examples {
    public class QuitAppPanel : Panel {
        private XButton cancelBtn;
        private XButton quitBtn;
        private XButton restartBtn;
    
        protected override void OnInit() {
            base.OnInit();
            quitBtn = transform.Find("QuitBtn").GetComponent<XButton>();
            cancelBtn = transform.Find("CancelBtn").GetComponent<XButton>();
            restartBtn = transform.Find("RestartBtn").GetComponent<XButton>();
        
            quitBtn.AddListener(Game.Instance.QuitGame, true);
            cancelBtn.AddListener(() => UIManager.Instance.CloseUI(UIType.QuitApp), true);
            restartBtn.AddListener(() => Game.Instance.RestartGame(new TestScene()), true);
        
            quitBtn.buttonSoundPath = "";
            restartBtn.buttonSoundPath = "";
        }

        protected override bool OnEscape() {
            return false;
        }
    }
}