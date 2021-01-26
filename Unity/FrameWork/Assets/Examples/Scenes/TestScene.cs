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
    public override void Enter() {
        Log.Debug("enter scene");
        EventManager.Register(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.Register(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.Register(EventType.OnEscape, OnEscape);

        AudioManager.Instance.PlayBGM("Audios/City_Spring_BG");
        AudioManager.Instance.EffectVolume = 0.1f;

        UIManager.Instance.OpenUI(UIType.Test1);
    }

    private void OnEscape(object[] args) {
        UIManager.Instance.OpenUI(UIType.QuitApp);
    }

    private void OnPanelOpened(object[] args) {
        Log.Debug((UIType)args[0] + " opened");
    }

    private void OnPanelClosed(object[] args) {
        Log.Debug((UIType)args[0] + " closed");
    }

    
    public override void Update() {

    }

    public override void Leave() {
        EventManager.Unregister(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.Unregister(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.Unregister(EventType.OnEscape, OnEscape);
        Log.Debug("leave scene");
    }
}