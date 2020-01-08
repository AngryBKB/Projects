using System;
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
    private FileManager fileManager;
    private SDKManager sdkManager;
    private Server server;

    private Coroutine coroutine;
    
#if UNITY_EDITOR
    public int version;
    public bool useAssetBundle;
    public bool decompressAssetBundle;
    public bool checkHotUpdate;
    public bool debugInfo;
    public bool forceHotUpdate;
#endif
    
    private void Awake() {
#if UNITY_EDITOR
        if (decompressAssetBundle) {
            IOHelper.DeleteDirectory(PathHelper.AssetsRootPath, true);
            PlayerPrefs.SetString("isDecompressedAssets", "False");
            PlayerPrefs.Save();
        }

//        GameObject temp = GameObject.Find("UI Root");
//        var uiRoot = Instantiate(temp).transform;
//        temp.SetActive(false);
//        uiRoot.name = temp.name;
//        
//        Transform canvasT = uiRoot.Find("Canvas").GetComponent<Canvas>().transform;
//        for (int i = 0; i < canvasT.childCount; i++) {
//            Transform child = canvasT.GetChild(i);
//            for (int j = 0; j < child.childCount; j++) {
//                DestroyImmediate(child.GetChild(j).gameObject);
//            }
//        }

        GameObject.Find("UI Root").SetActive(false);
        UIRootCreator.CreateUIRoot();
#endif

        DontDestroyOnLoad(gameObject);
        InitLauncher();
    }

    private static void InitLauncher() {
        GameObject prefab = Resources.Load<GameObject>("Launcher/Launcher");
        GameObject parent = GameObject.Find("UIRoot/Canvas");
        Instantiate(prefab, parent.transform, false);
    }

    public void StartGame() {
        Log.Debug("Start Game!");
        
        InitManagers();
        Destroy(GameObject.Find("UIRoot/Canvas/Launcher(Clone)"));
    }

    private void InitManagers() {
        GameObject go = new GameObject("SDKManager");
        go.AddComponent<SDKManager>();
        DontDestroyOnLoad(go);
        
        poolManager = PoolManager.Instance;
        fileManager = FileManager.Instance;
        timerManager = TimerManager.Instance;
        eventManager = EventManager.Instance;
        resourcesManager = ResourcesManager.Instance;
        languageManager = LanguageManager.Instance;
        configManager = ConfigManager.Instance;
        uiManager = UIManager.Instance;
        audioManager = AudioManager.Instance;
        sceneManager = SceneManager.Instance;
        sdkManager = SDKManager.Instance;
        server = Server.Instance;
        
        poolManager.Init();
        eventManager.Init();
        sdkManager.Init();
        fileManager.Init();
        timerManager.Init();
        resourcesManager.Init();
        configManager.Init();
        languageManager.Init();
        audioManager.Init();
        uiManager.Init();
        sceneManager.Init();
        server.Init();
        
        sceneManager.LoadScene(new TestScene());
        coroutine = StartCoroutine(OnUpdate());

        //server.Connect("127.0.0.1", 2345);
    }

    private IEnumerator OnUpdate() {
        while (true) {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                UIManager.Instance.OnEscape();
            }

            timerManager.Update(Time.deltaTime);
            sceneManager.Update();
            yield return null;
        }
    }
    
    public void Quit() {
        DisposeManagers();
        StopCoroutine(coroutine);
        coroutine = null;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Restart() {
        DisposeManagers();
        StopCoroutine(coroutine);
        coroutine = null;
        
        Log.Debug("Restart Game!");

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
        fileManager.Dispose();
        sdkManager.Dispose();
        poolManager.Dispose();
    }

    public Coroutine AddCoroutine(IEnumerator routine) {
        return StartCoroutine(routine);
    }

    [Obsolete("Use RemoveCoroutine(Coroutine)", true)]
    public void RemoveCoroutine(IEnumerator routine) {
        StopCoroutine(routine);
    }

    public void RemoveCoroutine(Coroutine routine) {
        StopCoroutine(routine);
    }
    
#if UNITY_EDITOR
    [HideInInspector] public string resourceManagerContent = string.Empty;
    [HideInInspector] public string assetBundleContent = string.Empty;
    [HideInInspector] public string poolManagerContent = string.Empty;
    [HideInInspector] public string configManagerContent = string.Empty;
    [HideInInspector] public string timerManagerContent = string.Empty;
   
    private void OnGUI() {
        if (!debugInfo) {
            return;
        }
        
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