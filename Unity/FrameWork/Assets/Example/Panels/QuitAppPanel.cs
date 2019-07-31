using UnityEngine;

public class QuitAppPanel : Panel {
    private XButton cancelBtn;
    private XButton quitBtn;
    
    protected override void OnInit() {
        base.OnInit();

        cancelBtn = transform.Find("CancelBtn").GetComponent<XButton>();
        quitBtn = transform.Find("QuitBtn").GetComponent<XButton>();
        
        cancelBtn.onClick.AddListener(() => UIManager.Instance.CloseUI(UIType.QuitApp));
        quitBtn.onClick.AddListener(() => GameManager.Instance.Quit());
        quitBtn.buttonSoundPath = "";
    }

    protected override bool OnEscape() {
        return false;
    }
}