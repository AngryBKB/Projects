using System.Collections;
using UnityEngine;

public sealed class GameManager : MonoSingleton<GameManager> {
    private void Awake() {
        DontDestroyOnLoad(gameObject);
        InitManagers();
    }

    private void InitManagers() {
#if UNITY_EDITOR
        StopAllCoroutines();
#endif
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
        
#if UNITY_EDITOR
//        if (Input.GetKeyDown(KeyCode.V)) {
//            InitManagers();
//        }
//        
//        if (Input.GetKeyDown(KeyCode.M)) {
//            Dispose();
//        }
#endif
    }
    
    public void Quit() {
        DisposeManagers();
#if UNITY_EDITOR
        StopAllCoroutines();
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void DisposeManagers() {
        SceneManager.Instance.Dispose();
        AudioManager.Instance.Dispose();
        UIManager.Instance.Dispose();
        ConfigManager.Instance.Dispose();
        LanguageManager.Instance.Dispose();
        EventManager.Instance.Dispose();
        ResourcesManager.Instance.Dispose();
        PoolManager.Instance.Dispose();
    }

#if UNITY_EDITOR
    private void OnDestroy() {
        StopAllCoroutines();
    }
#endif
    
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
    [HideInInspector] public string configManagerContent = string.Empty;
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

        if (Input.GetKey(KeyCode.F3) == false) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(poolManagerContent);
            GUILayout.EndVertical();
        }

        if (Input.GetKey(KeyCode.F4) == false) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(configManagerContent);
            GUILayout.EndVertical();
        }
    }
#endif
}