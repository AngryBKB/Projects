using UnityEngine;
using System.Collections;

namespace Framework.Core {
    [DisallowMultipleComponent]
    public sealed class Game : MonoSingleton<Game>
    {
        private PoolManager poolManager;
        private EventManager eventManager;
        private ResourceManager resourcesManager;
        private LanguageManager languageManager;
        private ConfigManager configManager;
        private UIManager uiManager;
        private AudioManager audioManager;
        private SceneManager sceneManager;
        private TimerManager timerManager;
        private FileManager fileManager;
        //private SDKManager sdkManager;
        //private Server server;

        public bool running { get; private set; }
    
#if UNITY_EDITOR
        public bool useAssetBundle;
        //public bool decompressAssetBundle;
        public bool checkHotUpdate;
        //public bool debugInfo;
#endif

        private void Awake() {
            //AssetBundle.SetAssetBundleDecryptKey("0123456789abcdef");
            DontDestroyOnLoad(gameObject);
            
#if UNITY_EDITOR
            // if (decompressAssetBundle) {
            //     IOUtility.SafeDelete(PathUtility.LocalAssetBundleRootPath);
            //     PlayerPrefs.SetString("isDecompressedAssets", "False");
            //     PlayerPrefs.Save();
            // }

            var temp = GameObject.Find("UI Root");
            if (temp != null) {
                temp.SetActive(false);
            }
#endif

            var uiRoot = UIRoot.CreateUIRoot();
            var go = InitLauncher();
            go.transform.SetParent(uiRoot.canvas.transform, false);
        }

        private GameObject InitLauncher()
        {
            AssetBundle assetBundle = null;
            
#if UNITY_EDITOR
            if (useAssetBundle) {
                var assetBundlePath = AssetBundleLoader.GetAssetBundlePath(PathUtility.AssetBundleLauncherFile);
                assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
            }
#else
            var assetBundlePath = AssetBundleLoader.GetAssetBundlePath(PathUtility.AssetBundleLauncherFile);
            assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
#endif

            var prefab = assetBundle != null ? assetBundle.LoadAsset<GameObject>("Assets/Resources/Launcher/Launcher.prefab") : Resources.Load<GameObject>("Launcher/Launcher");
            var go = Instantiate(prefab);
            var launcher = go.GetComponent<Launcher>();
            launcher.Run(assetBundle);
            
            return go;
        }

        public void StartGame() {
            Log.Debug("Start Game!");
        
            InitManagers();
            Destroy(GameObject.Find("UI Root/Canvas/Launcher(Clone)"));
            ResourceManager.Instance.UnloadUnusedAssets();
            running = true;
        }

        private void InitManagers() {
            // GameObject go = new GameObject("SDKManager");
            // go.AddComponent<SDKManager>();
            // DontDestroyOnLoad(go);
        
            poolManager = PoolManager.Instance;
            fileManager = FileManager.Instance;
            timerManager = TimerManager.Instance;
            eventManager = EventManager.Instance;
            resourcesManager = ResourceManager.Instance;
            languageManager = LanguageManager.Instance;
            configManager = ConfigManager.Instance;
            uiManager = UIManager.Instance;
            audioManager = AudioManager.Instance;
            sceneManager = SceneManager.Instance;
            //sdkManager = SDKManager.Instance;
            //server = Server.Instance;
        
            poolManager.Awake();
            eventManager.Awake();
            //sdkManager.Awake();
            fileManager.Awake();
            timerManager.Awake();
            resourcesManager.Awake();
            configManager.Awake();
            languageManager.Awake();
            audioManager.Awake();
            uiManager.Awake();
            sceneManager.Awake();

            poolManager.Start();
            eventManager.Start();
            //sdkManager.Start();
            fileManager.Start();
            timerManager.Start();
            resourcesManager.Start();
            configManager.Start();
            languageManager.Start();
            audioManager.Start();
            uiManager.Start();
            sceneManager.Start();
        
            sceneManager.LoadScene(new TestScene());
            //server.Connect("127.0.0.1", 2345);
        }

        private void Update() {
            if (running) {
                if (Input.GetKeyDown(KeyCode.Escape)) {
                    UIManager.Instance.OnEscape();
                }

                var dt = Time.deltaTime;
                timerManager.Update(dt);
                sceneManager.Update(dt);
                resourcesManager.Update(dt);
            }
        }

        public void QuitGame() {
            running = false;
            DisposeManagers();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void RestartGame() {
            running = false;
            DisposeManagers();

            Log.Debug("Restart Game!");

            InitManagers();
            running = true;
        }
    
        private void DisposeManagers() {
            sceneManager?.Dispose();
            audioManager?.Dispose();
            uiManager?.Dispose();
            configManager?.Dispose();
            languageManager?.Dispose();
            eventManager?.Dispose();
            timerManager?.Dispose();
            fileManager?.Dispose();
            //sdkManager?.Dispose();
            poolManager?.Dispose();
            resourcesManager?.Dispose();
        }

        public Coroutine AddCoroutine(IEnumerator routine) {
            return StartCoroutine(routine);
        }

        public void RemoveCoroutine(Coroutine routine) {
            StopCoroutine(routine);
        }
    
//#if UNITY_EDITOR
//        private void OnGUI() {
//            if (!running || !debugInfo) {
//                return;
//            }
//        
//            if (Input.GetKey(KeyCode.F1) == false) {
//                GUILayout.BeginVertical(new GUIStyle("box"));
//                GUILayout.Label(resourcesManager.ToString());
//                GUILayout.EndVertical();
//            }
//
//            if (Input.GetKey(KeyCode.F2) == false) {
//                GUILayout.BeginVertical(new GUIStyle("box"));
//                GUILayout.Label(poolManager.ToString());
//                GUILayout.EndVertical();
//            }
//
//            if (Input.GetKey(KeyCode.F3) == false) {
//                GUILayout.BeginVertical(new GUIStyle("box"));
//                GUILayout.Label(configManager.ToString());
//                GUILayout.EndVertical();
//            }
//
//            if (Input.GetKey(KeyCode.F4) == false) {
//                GUILayout.BeginVertical(new GUIStyle("box"));
//                GUILayout.Label(timerManager.ToString());
//                GUILayout.EndVertical();
//            }
//        }
//#endif
    }
}