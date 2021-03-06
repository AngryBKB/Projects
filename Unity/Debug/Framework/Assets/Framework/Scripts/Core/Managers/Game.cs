using UnityEngine;
using Cysharp.Threading.Tasks;
using IFix;

namespace Framework.Core
{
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
        public bool clearHotAssets;
        public bool enablePatches;
        public bool useAssetBundle;
        public bool checkHotUpdate;
#endif

        public bool logEnabled;
        public LogType logType;

        private void Awake()
        {
            gameObject.AddComponent<XDontDestroy>();

            Application.targetFrameRate = 60;
            Debug.unityLogger.logEnabled = logEnabled;
            Debug.unityLogger.filterLogType = logType;
            //AssetBundle.SetAssetBundleDecryptKey("0123456789abcdef");

#if UNITY_EDITOR
            var temp = GameObject.Find("UI Root");
            if (temp != null)
            {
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
            if (clearHotAssets)
            {
                IOUtility.ClearDirectory(PathUtility.HotAssetBundlePath);
            }

            if (useAssetBundle)
            {
                var assetBundlePath = AssetBundleLoader.GetAssetBundlePath(PathUtility.AssetBundleLauncherFile);
                assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
            }
#else
            var assetBundlePath = AssetBundleLoader.GetAssetBundlePath(PathUtility.AssetBundleLauncherFile);
            assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
#endif

            var prefab = assetBundle != null
                ? assetBundle.LoadAsset<GameObject>("Assets/Resources/Launcher/Launcher.prefab")
                : Resources.Load<GameObject>("Launcher/Launcher");
            var go = Instantiate(prefab);
            var launcher = go.GetComponent<Launcher>();
            launcher.Run(assetBundle).Forget();

            return go;
        }

        public void StartGame()
        {
            Debug.Log("Start Game!");
            
#if UNITY_EDITOR
            if (enablePatches)
            {
                IFixHelper.Init();
            }
#else
            IFixHelper.Init();
#endif

            InitManagers();
            InitComponents();
            running = true;
        }

        private void InitManagers()
        {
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

            StartManager();

            //sceneManager.LoadScene(new TestScene());
            //server.Connect("127.0.0.1", 2345);
        }

        private static void InitComponents()
        {
            XText.onAwake = XText.OnAwake;
        }

        private void StartManager()
        {
            resourcesManager.Start();
            poolManager.Start();
            eventManager.Start();
            //sdkManager.Start();
            fileManager.Start();
            timerManager.Start();
            configManager.Start();
            languageManager.Start();
            audioManager.Start();
            uiManager.Start();
            sceneManager.Start();
        }

        private void UpdateManager()
        {
            resourcesManager.Update();
            poolManager.Update();
            eventManager.Update();
            //sdkManager.Update();
            fileManager.Update();
            timerManager.Update();
            configManager.Update();
            languageManager.Update();
            audioManager.Update();
            uiManager.Update();
            sceneManager.Update();
        }

        private void Update()
        {
            if (!running)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UIManager.Instance.OnEscape();
            }

            UpdateManager();
        }

        public void QuitGame()
        {
            running = false;
            DisposeComponents();
            DisposeManagers();

#if UNITY_EDITOR
            if (enablePatches)
            {
                IFixHelper.Dispose();
            }
            UnityEditor.EditorApplication.isPlaying = false;
#else
            IFixHelper.Dispose();
            Application.Quit();
#endif
        }

        public void RestartGame(Scene scene)
        {
            running = false;
            DisposeComponents();
            DisposeManagers();

            Debug.Log("Restart Game!");

            InitManagers();
            InitComponents();
            sceneManager.LoadScene(scene).Forget();
            running = true;
        }

        private void DisposeManagers()
        {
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

        private static void DisposeComponents()
        {
            XText.onAwake = null;
        }
    }
}