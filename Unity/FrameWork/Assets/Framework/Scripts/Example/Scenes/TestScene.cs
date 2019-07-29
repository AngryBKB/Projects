using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public enum UIType {
    Test1,
    Test2,
    QuitApp
}

public class TestClass {
    
}

public class TestScene : Scene {
    private readonly List<GO_Reusable> _gos = new List<GO_Reusable>();
    public override void Enter() {
        Log.Debug("enter scene");
        EventManager.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        AudioManager.Instance.PlayBGM("Audios/City_Spring_BG");
        
//        AudioManager.Instance.EffectVolume = 0.2f;

        UIManager.Instance.OpenUI(UIType.Test1, 1);
        UIManager.Instance.OpenUI(UIType.Test2, 2, "a", true);
        Log.Debug(Language.Get("key1"));

        EventManager.RegisterEvent(EventType.OnEscape, OnEscape);
        ResourcesManager.LoadAssetAsync<GameObject>("aa/aa", o => { Log.Debug("aa = null " + (o == null).ToString()); });

        Heap<int> heap = new Heap<int>((l, r) => l > r);
        heap.Push(3);
        heap.Push(1);
        heap.Push(6);
        heap.Push(0);
        heap.Push(9);
        
        Log.Debug(heap.ToString());
    }

    private void OnEscape(object[] args) {
        Log.Debug("escape");
        UIManager.Instance.OpenUI(UIType.QuitApp);
    }

    private void OnPanelOpened(object[] args) {
        Log.Debug(args[0] + " open");
    }

    private void OnPanelClosed(object[] args) {
        Log.Debug(args[0] + " close");
    }

    private GameObject goo;
    public override void Update() {
        if (Input.GetKeyDown(KeyCode.S)) {
            UIManager.Instance.SendMessage(UIType.Test2, new Dictionary<string, object>(){ ["test"] = "from test scene"});
        }
    }

    public override void Leave() {
        EventManager.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.UnregisterEvent(EventType.OnEscape, OnEscape);
        Log.Debug("leave scene");
    }
}