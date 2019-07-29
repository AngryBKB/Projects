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
        Debug.Log("enter scene");
        EventManager.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        AudioManager.Instance.PlayBGM("Audios/City_Spring_BG");

//        AudioManager.Instance.PlayEffect("Remote");
//        AudioManager.Instance.PlayBGM("City_Spring_BG");
//        AudioManager.Instance.EffectVolume = 0.2f;
//
        UIManager.Instance.OpenUI(UIType.Test1);
        UIManager.Instance.OpenUI(UIType.Test2);
        Debug.Log(Language.Get("key1"));

        EventManager.RegisterEvent(EventType.OnEscape, OnEscape);
        ResourcesManager.LoadAssetAsync<GameObject>("aa/aa", o => { Debug.Log("aa = null " + (o == null).ToString()); });
    }

    private void OnEscape(object[] args) {
        Debug.Log("escape");
        UIManager.Instance.OpenUI(UIType.QuitApp);
    }

    private void OnPanelOpened(object[] args) {
        Debug.Log(args[0] + " open");
    }

    private void OnPanelClosed(object[] args) {
        Debug.Log(args[0] + " close");
    }

    private GameObject goo;
    public override void Update() {
        
    }

    public override void Leave() {
        EventManager.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.UnregisterEvent(EventType.OnEscape, OnEscape);
        Debug.Log("leave scene");
    }
}