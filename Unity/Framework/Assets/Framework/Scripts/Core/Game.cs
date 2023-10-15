using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public sealed class Game : MonoSingleton<Game>
    {
        [SerializeField]
        private string launcherFile = "Launcher/Launcher.prefab";
        
        private Assets assets;
        private Downloader downloader;
        public static readonly GameEvent<Enum> events = new GameEvent<Enum>();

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
            yield return assets.InitializeAsync();
            GameEntry.assets = assets;
            GameEntry.downloader = downloader;
            
            var uiRoot = UIRoot.CreateUIRoot();
            uiRoot.uiCamera.orthographic = false;
            InitLauncher(uiRoot.transform.Find("UI Canvas"));
        }

        private void InitLauncher(Transform parent)
        {
            var asset = assets.LoadAsset(launcherFile, typeof(GameObject), false);
            var go = asset.Instantiate(parent);
            var launcher = go.GetComponent<Launcher>();
            launcher.Run();
        }

        public IEnumerator StartGame()
        {
            Log.Debug("Game StartGame");
            var gameEntry = transform.Find("GameEntry").GetComponent<GameEntry>();
            yield return gameEntry.Init();
            
#if UNITY_EDITOR
            if (enablePatches)
            {
                IFixHelper.Init();
            }
#else
            IFixHelper.Init();
#endif

            DOTween.KillAll();
            
            Application.targetFrameRate = frameRate;
            Log.logEnabled = logEnabled;
            Log.filterLogType = logType;
        }

        public void QuitGame()
        {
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