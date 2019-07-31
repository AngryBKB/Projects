using System.Collections;
using System.Collections.Generic;
using System.Text;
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
    private readonly List<GO_Reusable> _gos = new List<GO_Reusable>();

    public override void Enter() {
        Log.Debug("enter scene");
        EventManager.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.RegisterEvent(EventType.OnEscape, OnEscape);

        AudioManager.Instance.PlayBGM("Audios/City_Spring_BG");
//        AudioManager.Instance.EffectVolume = 0.2f;

        UIManager.Instance.OpenUI(UIType.Test1);
        Log.Debug(Language.Get("key1"));
        
        Crc32 crc32 = new Crc32();

        string s = "abc123a";
        crc32.Update(Encoding.UTF8.GetBytes(s));
        Log.Debug(crc32.Value.ToString("X"));

        s = "abd12";
        crc32.Reset();
        crc32.Update(Encoding.UTF8.GetBytes(s));
        Log.Debug(crc32.Value.ToString("X"));

        Log.Debug(CRC32.Value(Encoding.UTF8.GetBytes(s)).ToString("X"));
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
        if (Input.GetKeyDown(KeyCode.R)) {
            GameManager.Instance.Restart();
        }
    }

    public override void Leave() {
        EventManager.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.UnregisterEvent(EventType.OnEscape, OnEscape);
        Log.Debug("leave scene");
    }
}