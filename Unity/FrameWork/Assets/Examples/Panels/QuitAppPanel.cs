using Framework.Core;
using UnityEngine;

public class QuitAppPanel : Panel {
    private XButton cancelBtn;
    private XButton quitBtn;
    private XButton restartBtn;
    
    protected override void OnInit() {
        base.OnInit();

        cancelBtn = transform.Find("CancelBtn").GetComponent<XButton>();
        quitBtn = transform.Find("QuitBtn").GetComponent<XButton>();
        restartBtn = transform.Find("RestartBtn").GetComponent<XButton>();
        
        cancelBtn.onClick.AddListener(() => UIManager.Instance.CloseUI(UIType.QuitApp));
        quitBtn.onClick.AddListener(Game.Instance.QuitGame);
        restartBtn.onClick.AddListener(Game.Instance.RestartGame);
        quitBtn.buttonSoundPath = "";
        restartBtn.buttonSoundPath = "";
    }

    protected override bool OnEscape() {
        return false;
    }
}