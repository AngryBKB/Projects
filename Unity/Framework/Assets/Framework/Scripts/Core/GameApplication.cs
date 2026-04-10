using System;
using System.Collections;
using UnityEngine;
using Framework.Property;
using Framework.Logger;
using LogType = Framework.Logger.LogType;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public sealed class GameApplication : MonoSingleton<GameApplication>
    {
        [SerializeField]
        private string launcherFile = "Launcher/Launcher.prefab";
        
        [SerializeField]
        private string entry = "Prefabs/GameEntry.prefab";
        
        [Range(1, 240)]
        public int frameRate = 60;
        public bool logEnabled = true;
        
        [ShowIf(field = nameof(logEnabled), value = true)]
        [Indent(level = 1)]
        public LogType logType = LogType.Log;
        
#if UNITY_EDITOR
        public bool isExitingPlayMode { get; private set; }
#endif

        public static readonly GameEvent<Enum> events = new GameEvent<Enum>();

#if UNITY_EDITOR
        protected override void Init()
        {
            EditorApplication.playModeStateChanged += PlayModeStateChanged;
        }

        private void PlayModeStateChanged(PlayModeStateChange playModeStateChange)
        {
            isExitingPlayMode = playModeStateChange == PlayModeStateChange.ExitingPlayMode;
        }
#endif
        
        private IEnumerator Start()
        {
            Log.Debug("GameApplication Start");
            Log.Debug(SystemHelper.systemInfo);

            Application.lowMemory += OnLowMemory;
            
#if UNITY_EDITOR
            var temp = FindObjectOfType<UIRoot>();
            if (temp != null)
            {
                temp.gameObject.SetActive(false);
            }
#endif

            yield return Assets.current.InitializeAsync();

#if !UNITY_EDITOR
            var asset = Assets.current.LoadAsset<ShaderVariantCollection>("Shaders/ShaderVariantCollect.shadervariants");
            asset.stayInMemory = true;
            asset.Cast<ShaderVariantCollection>().WarmUp();

            asset = Assets.current.LoadAsset<ShaderVariantCollection>("Shaders/ShaderVariants.shadervariants");
            asset.stayInMemory = true;
            asset.Cast<ShaderVariantCollection>().WarmUp();
#endif
            TextMeshProHelper.LoadDefaultTMPSettingsInstance();

            var uiRoot = UIRoot.CreateUIRoot();

            var layer = UIRoot.DesignLayers[0];
            InitLauncher(uiRoot.GetUILayers().Find(layer.name));
        }

        private void InitLauncher(Transform parent)
        {
            var asset = Assets.current.LoadAsset<GameObject>(launcherFile);
            asset.Instantiate(parent);
            asset.Release();
        }

        public IEnumerator StartGame()
        {
            Log.Debug("GameApplication StartGame");
            
            Application.targetFrameRate = frameRate;
            Log.logEnabled = logEnabled;
            Log.filterLogType = logType;
            
            var asset = Assets.current.LoadAsset<GameObject>(entry);
            asset.Instantiate();
            asset.Release();
            yield break;
        }

        public static void TryQuitGame()
        {
            if (hasInstance)
            {
                Instance.QuitGame();
            }
        }

        private void QuitGame()
        {
            Application.lowMemory -= OnLowMemory;
            
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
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
            var assets = Assets.current;
            if (assets == null || assets.UnloadUnusedAssets() == null)
            {
                Resources.UnloadUnusedAssets();
            }
        }
    }
}