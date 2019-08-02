using System.Collections;
using System.Collections.Generic;
using System.IO;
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

[System.Serializable]
public class TestClass {
    public int a;
    public string s;
    public bool b;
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

        var t = new TestClass {a = 1, s = "ss", b = true};

        FileManager.Instance.Save("testFile.txt", new Dictionary<string, string>(){["aa"] = "aa"});
        FileManager.Instance.Save("test11.txt", t);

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

    
    public override void Update() {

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