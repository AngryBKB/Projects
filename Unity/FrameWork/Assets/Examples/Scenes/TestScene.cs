using System.Collections;
using Framework.Core;

public enum UIType {
    Test1 = 1,
    Test2 = 2,
    QuitApp = 3,
    Loading = 4,
}

[System.Serializable]
public class TestClass {
    public int a;
    public string s;
    public bool b;
}

public class TestScene : Scene {
    public override IEnumerator Enter() {
        yield return base.Enter();
        
        Log.Debug("enter test scene");
        EventManager.Register(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.Register(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.Register(EventType.OnEscape, OnEscape);

        AudioManager.Instance.PlayBGM("Audios/City_Spring_BG");
        AudioManager.Instance.EffectVolume = 0.1f;
        
        UIManager.Instance.OpenUI(UIType.Test1);
    }

    private static void OnEscape(object[] args) {
        UIManager.Instance.OpenUI(UIType.QuitApp);
    }

    private static void OnPanelOpened(object[] args) {
        Log.Debug((UIType)args[0] + " opened");
    }

    private static void OnPanelClosed(object[] args) {
        Log.Debug((UIType)args[0] + " closed");
    }

    public override void Update() {

    }

    public override IEnumerator Leave() {
        EventManager.Unregister(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.Unregister(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.Unregister(EventType.OnEscape, OnEscape);
        UIManager.Instance.CloseUI(UIType.Test1);
        Log.Debug("leave test scene");
        return base.Leave();
    }
}