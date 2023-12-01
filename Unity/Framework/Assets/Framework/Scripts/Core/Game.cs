using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public sealed class Game : MonoSingletonNoCreate<Game>
    {
        [SerializeField]
        private string launcherFile = "Launcher/Launcher.prefab";
        
        [Range(30, 120)]
        public int frameRate;
        public bool logEnabled;
        public LogType logType;
        
#if UNITY_EDITOR
        public bool loginServer;
        
        [NonSerialized]
        public bool isExitingPlayMode; 
#endif

        public static readonly GameEvent<Enum> events = new GameEvent<Enum>();

#if UNITY_EDITOR
        protected override void Awake()
        {
            base.Awake();
            EditorApplication.playModeStateChanged += PlayModeStateChanged;
        }

        private void PlayModeStateChanged(PlayModeStateChange playModeStateChange)
        {
            isExitingPlayMode = playModeStateChange == PlayModeStateChange.ExitingPlayMode;
        }
#endif
        
        private IEnumerator Start()
        {
            Log.Debug("Game Start");
            Log.Debug(SystemHelper.SystemInfo);

            DOTween.Init();
            Application.lowMemory += OnLowMemory;

#if UNITY_EDITOR
            var temp = FindObjectOfType<UIRoot>();
            if (temp != null)
            {
                temp.gameObject.SetActive(false);
            }
#endif

            var assets = transform.Find("Assets").GetComponent<Assets>();
            var downloader = transform.Find("Downloader").GetComponent<Downloader>();
            yield return assets.InitializeAsync();
            
            // var asset = assets.LoadAsset<ShaderVariantCollection>("Shaders/ShaderVariants.shadervariants");
            // asset.stayInMemory = true;
            // asset.Cast<ShaderVariantCollection>().WarmUp();
            
            GameEntry.assets = assets;
            GameEntry.downloader = downloader;
            
            var uiRoot = UIRoot.CreateUIRoot();
            uiRoot.uiCamera.orthographic = false;
            InitLauncher(uiRoot.transform.Find("UI Canvas"));
        }

        private void InitLauncher(Transform parent)
        {
            var asset = GameEntry.assets.LoadAsset<GameObject>(launcherFile);
            var go = asset.Instantiate(parent);
            var launcher = go.GetComponent<Launcher>();
            launcher.Run();
            asset.Release();
        }

        public IEnumerator StartGame()
        {
            Log.Debug("Game StartGame");
            var gameEntry = transform.Find("GameEntry").GetComponent<GameEntry>();
            yield return gameEntry.Init();

            //DOTween.KillAll();
            
            Application.targetFrameRate = frameRate;
            Log.logEnabled = logEnabled;
            Log.filterLogType = logType;
        }

        public void QuitGame()
        {
            Application.lowMemory -= OnLowMemory;
            
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

#if UNITY_EDITOR
        protected override void OnDestroy()
        {
            EditorApplication.playModeStateChanged -= PlayModeStateChanged;
            base.OnDestroy();
        }
#endif
        private static void OnLowMemory()
        {
            var assets = GameEntry.assets;
            if (assets == null || assets.UnloadUnusedAssets() == null)
            {
                Resources.UnloadUnusedAssets();
            }
        }
    }
}