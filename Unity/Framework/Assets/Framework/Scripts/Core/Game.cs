using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public sealed class Game : MonoSingleton<Game>
    {
        private Assets assets;
        private Downloader downloader;
        private GameEntry gameEntry;
        public static readonly GameEvent<Enum> events = new GameEvent<Enum>();

        public bool isStarted { get; private set; }

#if UNITY_EDITOR
        public bool enablePatches;
#endif

        [Range(30, 120)]
        public int frameRate;
        public bool logEnabled;
        public LogType logType;

        private void Awake()
        {
            Log.Debug("Game Awake");
            
            DOTween.Init();
            Application.lowMemory += OnLowMemory;
            //AssetBundle.SetAssetBundleDecryptKey("0123456789abcdef");

#if UNITY_EDITOR
            var temp = GameObject.Find("UI Root");
            if (temp != null)
            {
                temp.SetActive(false);
            }
#endif
        }

        private IEnumerator Start()
        {
            Log.Debug("Game Start");
            Log.Debug(SystemHelper.SystemInfo);
            
            assets = transform.Find("Assets").GetComponent<Assets>();
            downloader = transform.Find("Downloader").GetComponent<Downloader>();
            gameEntry = transform.Find("GameEntry").GetComponent<GameEntry>();
            yield return assets.InitializeAsync();
            GameEntry.SetAssets(assets);
            GameEntry.SetDownloader(downloader);
            
            var uiRoot = UIRoot.CreateUIRoot();
            uiRoot.uiCamera.orthographic = false;
            InitLauncher(uiRoot.transform.Find("UI Canvas"));
        }

        private void InitLauncher(Transform parent)
        {
            const string launcherFile = "Launcher/Launcher.prefab";
#if UNITY_EDITOR
            AssetBundle assetBundle = null;
            GameObject prefab;
            if (assets.loaderType == AssetLoaderType.AssetBundle)
            {
                var assetBundlePath = assets.GetAssetLoadPath(launcherFile);
                assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
                prefab = assetBundle.LoadAsset<GameObject>(assets.GetAssetLoadName(launcherFile));
            }
            else
            {
                prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(assets.GetAssetLoadName(launcherFile));
            }
#else
            var assetBundlePath = assets.GetAssetLoadPath(launcherFile);
            var assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
            var prefab = assetBundle.LoadAsset<GameObject>(assets.GetAssetLoadName(launcherFile));
#endif
       
            var go = Instantiate(prefab, parent, false);
            var launcher = go.GetComponent<Launcher>();
            launcher.Run(assetBundle);
        }

        public IEnumerator StartGame()
        {
            Log.Debug("Game StartGame");
            gameEntry.gameObject.SetActive(true);
            yield return gameEntry.Entry();
            
#if UNITY_EDITOR
            if (enablePatches)
            {
                IFixHelper.Init();
            }
#else
            IFixHelper.Init();
#endif

            DOTween.KillAll();
            isStarted = true;
            
            Application.targetFrameRate = frameRate;
            Log.logEnabled = logEnabled;
            Log.filterLogType = logType;
        }

        public void QuitGame()
        {
            isStarted = false;
            Application.lowMemory -= OnLowMemory;
            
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

        private void OnLowMemory()
        {
            if (assets == null || assets.UnloadUnusedAssets() == null)
            {
                Resources.UnloadUnusedAssets();
            }
        }
    }
}