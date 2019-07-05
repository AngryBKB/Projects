using System;
using UnityEngine;

public class TestScene : Scene {
    public override void Enter() {
        Debug.Log("enter scene");
        EventManager.RegisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        EventManager.RegisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayEffect("Remote");
        AudioManager.Instance.PlayBGM("City_Spring_BG");
        AudioManager.Instance.EffectVolume = 0.2f;

        UIManager.Instance.OpenUI(UIType.Test1);
        UIManager.Instance.OpenUI(UIType.Test2);
    }

    private void OnPanelOpened(Enum eventtype, object[] args) {
        Debug.Log(args[0] + " open");
    }

    private void OnPanelClosed(Enum key, object[] args) {
        Debug.Log(args[0] + " close");
    }

    public override void Update() {
        if (Input.GetKeyDown(KeyCode.H)) {
            UIManager.Instance.HideUI(UIType.Test2);
        }

        if (Input.GetKeyDown(KeyCode.S)) {
            UIManager.Instance.ShowUI(UIType.Test2);
        }
    }

    public override void Leave() {
        EventManager.UnregisterEvent(EventType.OnPanelClosed, OnPanelClosed);
        EventManager.UnregisterEvent(EventType.OnPanelOpened, OnPanelOpened);
        Debug.Log("leave scene");
    }
}