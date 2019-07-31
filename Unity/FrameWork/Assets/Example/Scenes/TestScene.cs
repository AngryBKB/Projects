using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public enum UIType {
    Test1,
    Test2,
    QuitApp,
    Loading
}

public class TestScene : Scene {
    private readonly List<GO_Reusable> _gos = new List<GO_Reusable>();
    public override void Enter() {
        Log.Debug("enter scene");
        EventManager.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.RegisterEvent(EventType.OnEscape, OnEscape);
        
        AudioManager.Instance.PlayBGM("Audios/City_Spring_BG");
//        AudioManager.Instance.EffectVolume = 0.2f;

        UIManager.Instance.OpenUI(UIType.Test1, 1);
        UIManager.Instance.OpenUI(UIType.Test2, 2, "a", true);
        Log.Debug(Language.Get("key1"));

        ResourcesManager.LoadAssetAsync<GameObject>("aa/aa", o => { Log.Debug("aa = null " + (o == null).ToString()); });

        TimerManager.Instance.AddTimer(TimerTest , 1);
        TimerManager.Instance.AddTimerRepeating(TimerTest2, 5, 0.4f);
    }

    private void TimerTest() {
        Debug.Log("update");
    }
    
    private void TimerTest2() {
        Debug.Log("update2");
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
    
    public override void Update() {
        if (Input.GetKeyDown(KeyCode.S)) {
            TimerManager.Instance.RemoveTimer(TimerTest2);
        }
    }

    public override void Leave() {
        EventManager.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.UnregisterEvent(EventType.OnEscape, OnEscape);
        Log.Debug("leave scene");
    }
}