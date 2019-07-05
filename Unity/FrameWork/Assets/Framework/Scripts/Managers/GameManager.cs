using System;
using UnityEngine;

public class GameManager : MonoBehaviour {
    private void Awake() {
        DontDestroyOnLoad(gameObject);
        
        ConfigManager.Instance.Init(() => {
            EventManager.Instance.Init();
            ResourcesManager.Instance.Init();
            UIManager.Instance.Init();
            AudioManager.Instance.Init(null, gameObject);
            SceneManager.Instance.Init();
        }, "ConfigBytes/Config");
    }

    private void Start() {
        SceneManager.Instance.SetupStartScene(new TestScene());
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            UIManager.Instance.OnEscape();
        }
        
        SceneManager.Instance.UpdateScene();
    }

    private void OnDestroy() {
        SceneManager.Instance.Dispose();
        AudioManager.Instance.Dispose();
        UIManager.Instance.Dispose();
        ResourcesManager.Instance.Dispose();
        EventManager.Instance.Dispose();
        ConfigManager.Instance.Dispose();
    }
}