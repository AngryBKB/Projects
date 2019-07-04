using System;
using UnityEngine;

public class GameManager : MonoBehaviour {
    private void Awake() {
        ConfigManager.Instance.Init(() => {
            ResourcesManager.Instance.Init();
            UIManager.Instance.Init();
            AudioManager.Instance.Init();
            SceneManager.Instance.Init();
        }, "ConfigBytes/Config");
    }

    private void Start() {
        SceneManager.Instance.PushScene(new TestScene());
    }

    private void OnDestroy() {
        SceneManager.Instance.Init();
        AudioManager.Instance.Dispose();
        UIManager.Instance.Dispose();
        ResourcesManager.Instance.Dispose();
        ConfigManager.Instance.Dispose();
    }
}