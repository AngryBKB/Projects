using System.Collections;
using UnityEngine;

public sealed class GameManager : MonoSingleton<GameManager> {
    private void Awake() {
        DontDestroyOnLoad(gameObject);
        PoolManager.Instance.Init(() => 
            EventManager.Instance.Init(() => 
                ResourcesManager.Instance.Init(() => 
                    LanguageManager.Instance.Init(() =>
                            ConfigManager.Instance.Init(() => {
                                UIManager.Instance.Init();
                                AudioManager.Instance.Init(null, gameObject);
                                SceneManager.Instance.Init(null, new TestScene());
                            }, "ConfigBytes/Config")
                        , "Languages/Language")
                )
            ), gameObject);
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            UIManager.Instance.OnEscape();
        }
        
        SceneManager.Instance.UpdateScene();
    }

    public void Dispose() {
        SceneManager.Instance.Dispose();
        AudioManager.Instance.Dispose();
        UIManager.Instance.Dispose();
        ConfigManager.Instance.Dispose();
        LanguageManager.Instance.Dispose();
        EventManager.Instance.Dispose();
        PoolManager.Instance.Dispose();
        ResourcesManager.Instance.Dispose();

        StopAllCoroutines();
    }

    private void OnDestroy() {
        Dispose();
    }

    public Coroutine AddCoroutine(IEnumerator routine) {
        return StartCoroutine(routine);
    }

    public void RemoveCoroutine(IEnumerator routine) {
        StopCoroutine(routine);
    }
#if UNITY_EDITOR
    [HideInInspector] public string resourceManagerContent = string.Empty;
    [HideInInspector] public string assetBundleContent = string.Empty;
    [HideInInspector] public string poolManagerContent = string.Empty;
    private void OnGUI() {
        if (Input.GetKey(KeyCode.F1) == false) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(resourceManagerContent);
            GUILayout.EndVertical();
        }
        
        if (Input.GetKey(KeyCode.F2) == false) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(assetBundleContent);
            GUILayout.EndVertical();
        }

        if (Input.GetKeyDown(KeyCode.F3) == false) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(poolManagerContent);
            GUILayout.EndVertical();
        }
    }
#endif
}