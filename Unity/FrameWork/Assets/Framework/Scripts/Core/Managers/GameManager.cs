using System.Collections;
using UnityEngine;

public class GameManager : MonoSingleton<GameManager> {
    private void Awake() {
        DontDestroyOnLoad(gameObject);
        EventManager.Instance.Init(() => 
            PoolManager.Instance.Init(() => 
                ResourcesManager.Instance.Init(() => 
                    LanguageManager.Instance.Init(() => 
                        ConfigManager.Instance.Init(() => {
                            UIManager.Instance.Init();
                            AudioManager.Instance.Init(null, gameObject);
                            SceneManager.Instance.Init(null, new TestScene());
                        }, "ConfigBytes/Config")
                    , "Languages/Language")
                , gameObject)
            )
        );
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
        ConfigManager.Instance.Dispose();
        LanguageManager.Instance.Dispose();
        ResourcesManager.Instance.Dispose();
        PoolManager.Instance.Dispose();
        EventManager.Instance.Dispose();

        StopAllCoroutines();
    }

    public Coroutine AddCoroutine(IEnumerator routine) {
        return StartCoroutine(routine);
    }

    public void RemoveCoroutine(IEnumerator routine) {
        StopCoroutine(routine);
    }
}