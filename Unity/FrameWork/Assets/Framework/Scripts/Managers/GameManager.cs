using UnityEngine;

public class GameManager : MonoBehaviour {
    private void Awake() {
        ConfigManager.Instance.Init(() => {
            ResourcesManager.Instance.Init();
            UIManager.Instance.Init();
            AudioManager.Instance.Init();
        }, "ConfigBytes/Config");
    }

    private void OnDestroy() {
        AudioManager.Instance.Dispose();
        UIManager.Instance.Dispose();
        ResourcesManager.Instance.Dispose();
        ConfigManager.Instance.Dispose();
    }
}