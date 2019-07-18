using System.Collections;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager> {
    private void Awake() {
        DontDestroyOnLoad(gameObject);

        ResourcesManager.Instance.Init(() => {
            LanguageManager.Instance.Init(() => {
                ConfigManager.Instance.Init(() => {
                    PoolManager.Instance.Init(() => {
                        EventManager.Instance.Init();
                        UIManager.Instance.Init();
                        AudioManager.Instance.Init(null, gameObject);
                        SceneManager.Instance.Init(null, new TestScene());
                    }, gameObject);
                }, "ConfigBytes/Config");
            }, "Languages/Language");
        });
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            UIManager.Instance.OnEscape();
        }
        
        SceneManager.Instance.UpdateScene();
    }

    private void OnDestroy() {
        StopAllCoroutines();
        
        SceneManager.Instance.Dispose();
        AudioManager.Instance.Dispose();
        UIManager.Instance.Dispose();
        EventManager.Instance.Dispose();
        PoolManager.Instance.Dispose();
        ConfigManager.Instance.Dispose();
        LanguageManager.Instance.Dispose();
        ResourcesManager.Instance.Dispose();
    }

    public Coroutine AddCoroutine(IEnumerator routine) {
        return StartCoroutine(routine);
    }

    public void DeleteCoroutine(Coroutine coroutine) {
        StopCoroutine(coroutine);
    }
}