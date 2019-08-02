using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using ICSharpCode.SharpZipLib.Checksums;
using UnityEngine;
using UnityEngine.Networking;

public enum UIType {
    Test1,
    Test2,
    QuitApp,
    Loading
}

public class TestScene : Scene {
    public override void Enter() {
        Log.Debug("enter scene");
        EventManager.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.RegisterEvent(EventType.OnEscape, OnEscape);

        AudioManager.Instance.PlayBGM("Audios/City_Spring_BG");
//        AudioManager.Instance.EffectVolume = 0.2f;

        UIManager.Instance.OpenUI(UIType.Test1);
    }

    private void OnEscape(object[] args) {
        Log.Debug("escape");
        UIManager.Instance.OpenUI(UIType.QuitApp);
    }

    private void OnPanelOpened(object[] args) {
        Log.Debug(args[0] + " opened");
    }

    private void OnPanelClosed(object[] args) {
        Log.Debug(args[0] + " closed");
    }


    private Coroutine c;
    public override void Update() {
//        if (Input.GetKeyDown(KeyCode.R)) {
//            GameManager.Instance.Restart();
//        }

        if (Input.GetKeyDown(KeyCode.S)) {
           c = GameManager.Instance.AddCoroutine(Test());
        }

        if (Input.GetKeyDown(KeyCode.D)) {
//            GameManager.Instance.RemoveCoroutine(Test());
            GameManager.Instance.StopCoroutine(c);
        }
    }

    private IEnumerator Test() {
        while (true) {
            Log.Debug("test cor");
            yield return null;
        }
    }

    public override void Leave() {
        EventManager.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.UnregisterEvent(EventType.OnEscape, OnEscape);
        Log.Debug("leave scene");
    }
}