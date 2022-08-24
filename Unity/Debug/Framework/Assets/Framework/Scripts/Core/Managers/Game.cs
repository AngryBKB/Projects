using System;
using System.Collections;
using UnityEngine;
using DG.Tweening;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public sealed class Game : MonoSingleton<Game>
    {
        private GameEntry gameEntry;
        public static readonly GameEvent<Enum> events = new GameEvent<Enum>();

        public bool isStarted { get; private set; }

#if UNITY_EDITOR
        public bool clearHotAssets;
        public bool enablePatches;
        public bool useAssetBundle;
        public bool checkHotUpdate;
#endif

        [Range(30, 120)]
        public int frameRate;
        public bool logEnabled;
        public LogType logType;

        private void Awake()
        {
            DOTween.Init();
            Application.targetFrameRate = frameRate;
            Log.logEnabled = logEnabled;
            Log.filterLogType = logType;
            //AssetBundle.SetAssetBundleDecryptKey("0123456789abcdef");

#if UNITY_EDITOR
            var temp = GameObject.Find("UI Root");
            if (temp != null)
            {
                temp.SetActive(false);
            }
            
            if (clearHotAssets)
            {
                IOUtility.ClearDirectory(PathUtility.HotAssetBundlePath);
            }
#endif
        }

        private void Start()
        {
            gameEntry = transform.Find("GameEntry").GetComponent<GameEntry>();
            var uiRoot = UIRoot.CreateUIRoot();
            InitLauncher(uiRoot.uiCanvas.transform);
        }

        private void InitLauncher(Transform parent)
        {
            AssetBundle assetBundle = null;
            GameObject prefab;
            
#if UNITY_EDITOR
            if (useAssetBundle)
            {
                var assetBundlePath = AssetBundleLoader.GetAssetBundlePath(PathUtility.AssetBundleLauncherName);
                assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
                prefab = assetBundle.LoadAsset<GameObject>("Assets/Contents/Launcher/Launcher.prefab");
            }
            else
            {
                prefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Contents/Launcher/Launcher.prefab");
            }
#else
            var assetBundlePath = AssetBundleLoader.GetAssetBundlePath(PathUtility.AssetBundleLauncherName);
            assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
            prefab = assetBundle.LoadAsset<GameObject>("Assets/Contents/Launcher/Launcher.prefab");
#endif
       
            var go = Instantiate( prefab, parent, false);
            var launcher = go.GetComponent<Launcher>();
            launcher.Run(assetBundle).Forget();
        }

        public IEnumerator StartGame()
        {
            Log.Debug("Start Game!");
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
        }

        public void QuitGame()
        {
            isStarted = false;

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

        public void RestartGame()
        {
            Log.Debug("Restart Game!");
            events.Dispose();
            DOTween.KillAll();
        }
    }
}