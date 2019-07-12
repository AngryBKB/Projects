using UnityEngine;

public class QuitAppPanel : Panel {
    protected override void OnInit() {
        base.OnInit();
//#if UNITY_EDITOR
//        UnityEditor.EditorApplication.isPlaying = false;
//#else
//        Application.Quit();
//#endif
    }

    protected override bool OnEscape() {
        return false;
    }
}