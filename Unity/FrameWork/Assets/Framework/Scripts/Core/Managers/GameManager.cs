using System.Collections;
using UnityEngine;

public sealed class GameManager : MonoSingleton<GameManager> {
    private PoolManager poolManager;
    private EventManager eventManager;
    private ResourcesManager resourcesManager;
    private LanguageManager languageManager;
    private ConfigManager configManager;
    private UIManager uiManager;
    private AudioManager audioManager;
    private SceneManager sceneManager;
    private TimerManager timerManager;
    
#if UNITY_EDITOR
    public bool useAssetBundle;
    public bool recompressAssetBundle;
#endif
    
    private void Awake() {
#if UNITY_EDITOR
        if (recompressAssetBundle) {
            if (System.IO.Directory.Exists(PathHelper.AssetBundleRootPath)) {
                System.IO.Directory.Delete(PathHelper.AssetBundleRootPath, true);
                PlayerPrefs.SetString("isDecompressedAssetBundle", "False");
            }
        }
#endif

        DontDestroyOnLoad(gameObject);
        InitLauncher();
    }

    private static void InitLauncher() {
        GameObject prefab = Resources.Load<GameObject>("Prefabs/Launcher");
        GameObject parent = GameObject.Find("UIRoot/Canvas/Top");
        Instantiate(prefab, parent.transform, false);
    }

    public void StartGame() {
        Log.Debug("Start game!");
        Resources.UnloadUnusedAssets();
        StopAllCoroutines();
        InitManagers();
    }

    private void InitManagers() {
        poolManager = PoolManager.Instance;
        timerManager = TimerManager.Instance;
        eventManager = EventManager.Instance;
        resourcesManager = ResourcesManager.Instance;
        languageManager = LanguageManager.Instance;
        configManager = ConfigManager.Instance;
        uiManager = UIManager.Instance;
        audioManager = AudioManager.Instance;
        sceneManager = SceneManager.Instance;

        poolManager.Init(() =>
            timerManager.Init(() =>
                eventManager.Init(() =>
                    resourcesManager.Init(() =>
                        languageManager.Init(() =>
                            configManager.Init(() => {
                                    uiManager.Init();
                                    audioManager.Init(null, gameObject);
                                    sceneManager.Init(null, new TestScene());
                                }, "ConfigBytes/Config"
                            ), "Languages/Language")
                    )
                )
            ), gameObject);
    }

    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            UIManager.Instance.OnEscape();
        }
        
        SceneManager.Instance.UpdateScene();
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

    public void Restart() {
        DisposeManagers();
        StopAllCoroutines();
        
        Log.Debug("Restart game!");
        InitManagers();
    }
    
    private void DisposeManagers() {
        sceneManager.Dispose();
        audioManager.Dispose();
        uiManager.Dispose();
        configManager.Dispose();
        languageManager.Dispose();
        eventManager.Dispose();
        resourcesManager.Dispose();
        timerManager.Dispose();
        poolManager.Dispose();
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
    [HideInInspector] public string configManagerContent = string.Empty;
    [HideInInspector] public string timerManagerContent = string.Empty;
   
    private void OnGUI() {
        if (Input.GetKey(KeyCode.F1) == false && resourceManagerContent != string.Empty) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(resourceManagerContent);
            GUILayout.EndVertical();
        }
        
        if (Input.GetKey(KeyCode.F2) == false && assetBundleContent != string.Empty) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(assetBundleContent);
            GUILayout.EndVertical();
        }

        if (Input.GetKey(KeyCode.F3) == false && poolManagerContent != string.Empty) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(poolManagerContent);
            GUILayout.EndVertical();
        }

        if (Input.GetKey(KeyCode.F4) == false && configManagerContent != string.Empty) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(configManagerContent);
            GUILayout.EndVertical();
        }

        if (Input.GetKey(KeyCode.F5) == false && timerManagerContent != string.Empty) {
            GUILayout.BeginVertical(new GUIStyle("box"));
            GUILayout.Label(timerManagerContent);
            GUILayout.EndVertical();
        }
    }
#endif
}