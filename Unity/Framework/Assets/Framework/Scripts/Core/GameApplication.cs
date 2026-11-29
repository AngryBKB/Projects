using System.Collections;
using UnityEngine;
using Framework.Property;
using Framework.Logger;
using LogType = Framework.Logger.LogType;
using Framework.ActionLists;
using UnityEngine.Rendering.Universal;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Core
{
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(int.MinValue)]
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
        public LogType logType = LogType.Debug;
        
        public static readonly EventBus eventBus = new EventBus();

        public static bool isQuitting { get; private set; }
        public static readonly ActionList quittingAction = new ActionList();
        public static readonly ActionList quitAction = new ActionList();

        public static bool isAlive
        {
            get
            {
                return hasInstance && !isQuitting;
            }
        }

        protected override void Init()
        {
            Application.wantsToQuit += OnWantsToQuit;
        }

        private static bool OnWantsToQuit()
        {
            OnQuitting();
            return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Initialize()
        {
            isQuitting = false;
        }
        
        private IEnumerator Start()
        {
            Log.Debug("GameApplication Start");
            Log.Debug(SystemHelper.systemInfo);
            
#if UNITY_EDITOR
            var temp = FindObjectOfType<UIRoot>();
            if (temp != null)
            {
                temp.gameObject.SetActive(false);
                
                var mainCamera = Camera.main;
                if (mainCamera != null)
                {
                    var additionalCameraData = mainCamera.GetUniversalAdditionalCameraData();
                    if (additionalCameraData.renderType == CameraRenderType.Base)
                    {
                        additionalCameraData.cameraStack.Remove(temp.GetUICamera());
                    }
                }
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

            var layer = UIRoot.firstDesignLayer;
            InitLauncher(uiRoot.GetUILayersRoot().Find(layer.name));
        }

        private void InitLauncher(Transform parent)
        {
            var asset = Assets.current.LoadAsset<GameObject>(launcherFile);
            using var assetScope = new AssetScope(asset);
            asset.Instantiate(parent);
        }

        public IEnumerator StartGame()
        {
            Log.Debug("GameApplication StartGame");
            
            Application.targetFrameRate = frameRate;
            Log.logEnabled = logEnabled;
            Log.filterLogType = logType;
            
            var asset = Assets.current.LoadAsset<GameObject>(entry);
            using var assetScope = new AssetScope(asset);
            asset.Instantiate();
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
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private static void OnQuitting()
        {
            if (isQuitting)
            {
                return;
            }
            
            isQuitting = true;
            InvokeQuitAction();
        }

        private static void InvokeQuitAction()
        {
            quittingAction.Invoke();
            quitAction.Invoke();
        }

        protected override void OnDestroy()
        {
            Application.wantsToQuit -= OnWantsToQuit;
            eventBus.Dispose();
            Log.Dispose();
            base.OnDestroy();
        }
    }
}