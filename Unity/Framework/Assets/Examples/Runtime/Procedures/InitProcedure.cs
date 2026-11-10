using System.Collections;
using System.Collections.Generic;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extension;
using Framework.Core.Game;
using Framework.GameplayTags;
using Framework.Initialize;
using Framework.Logger;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Pool;

namespace Examples
{
    public class InitProcedure : ExampleProcedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();

#if !UNITY_EDITOR
            var type = typeof(Cysharp.Threading.Tasks.PlayerLoopHelper);
            type.InvokeMember("Init", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.InvokeMethod, null, null, null);
#endif
            
            UIManager.defaultCustomCreateUIOperation = config => new ExampleUIOperation(config);
            
            var op = GameContext.ui.OpenUI(UIType.Init);
            yield return op;

            var initPanel = op.Cast<InitUI>();
            
            GameContext.net.Init(Network.current);

#if UNITY_EDITOR
            var l = ListPool<int>.Get();
            l.Add(1);

            var s = JsonConvert.SerializeObject(l);
            ListPool<int>.Release(l);

            l = JsonConvert.DeserializeObject<List<int>>(s);
            ListPool<int>.Release(l);
#endif
            
            SingletonCreator.Setup();
            ModelRendererPool.SetupInstance();
            UIBGMaskManager.SetupInstance();
            CameraManager.SetupInstance();
            LightManager.SetupInstance();
            NetworkDiscoveryLockstep.SetupInstance();
            GameDatabaseContainer.SetupInstance();

            var go = new GameObject(nameof(Light));
            var cachedLight = go.AddComponent<Light>();
            cachedLight.type = LightType.Directional;
            cachedLight.shadows = LightShadows.Soft;

            go.AddComponent<LightProxy>();

            // go = new GameObject(nameof(NetworkManager));
            // var networkManager = go.AddComponent<NetworkManager>();
            // var asset = Assets.current.LoadAsset<NetworkPrefabsList>("ScriptableAssets/NetworkPrefabsList.asset");
            // networkManager.networkConfig.prefabsLists.Add(asset.Cast<NetworkPrefabsList>());
            // asset.stayInMemory = true;

            var mainCamera = GetMainCamera();
            
            go = mainCamera.gameObject;
            go.AddComponent<CameraEffectHandler>();
            go.AddComponent<CameraCaptureHandler>();
            var cameraHandler = go.AddComponent<CameraHandler>();
            cameraHandler.SetCameraType(CameraType.Scene);
            
            var uiCamera = GameContext.ui.uiRoot.GetUICameraGameObject();
            uiCamera.AddComponent<CameraEffectHandler>();
            uiCamera.AddComponent<CameraCaptureHandler>();
            
            cameraHandler = uiCamera.AddComponent<CameraHandler>();
            cameraHandler.SetCameraType(CameraType.UI);

            var asset = Assets.current.LoadAsset<GameplayTagAsset>("ScriptableAssets/GameplayTagAsset.asset");
            using var assetScore = new AssetScope(asset);
            GameplayTagsManager.Instance.Init(asset.Cast<GameplayTagAsset>());
            
            // var keys = new string[]
            // {
            //     RedDotKey.MainRedPanelView,
            //     RedDotKey.MainRedPanelPage1,
            //     RedDotKey.MainRedPanelPage2,
            // };
            
            kcp2k.Log.Info = Log.Debug;
            kcp2k.Log.Warning = Log.Warning;
            kcp2k.Log.Error = Log.Error;
            
            MessageTypeHelper.Init();
            CommandTypeHelper.Init();
            
            RedDotSystem.Instance.InitNode(GameplayTag.RequestGameplayTag("RedDot"));
            go = new GameObject(nameof(EntitySystemUpdater));
            go.AddComponent<EntitySystemUpdater>();
            
            go = new GameObject(nameof(GameApplicationEventChecker));
            go.AddComponent<GameApplicationEventChecker>();
            
            go = new GameObject(nameof(XCoroutineUpdater));
            go.AddComponent<XCoroutineUpdater>();
            
            go = new GameObject(nameof(ScreenResolutionChangeChecker));
            go.AddComponent<ScreenResolutionChangeChecker>();

            var operations = new OperationContainer();
            op = GameContext.ui.OpenUI(UIType.FloatingText);
            op.locked = true;
            operations.Add(op);
            
            op = GameContext.ui.OpenUI(UIType.NetworkListener);
            op.locked = true;
            operations.Add(op);
            
            op = GameContext.ui.OpenUI(UIType.Confirm);
            op.locked = true;
            operations.Add(op);
            
            op = GameContext.ui.OpenUI(UIType.Fading);
            op.locked = true;
            operations.Add(op);

            yield return operations;
            operations.Dispose();
            
            var time = 0f;
            while (time <= 1)
            {
                time += Time.deltaTime * 1.5f;
                initPanel.SetProgress(time);
                yield return null;
            }

            GameContext.ui.CloseUI(UIType.Init, true);
        }

        public override void Start()
        {
            var operation = GameContext.procedure.Change<LoginProcedure>();
            operation.onComplete += _ =>
            {
                var launcher = Object.FindObjectOfType<Launcher>();
                if (launcher != null)
                {
                    launcher.Close();
                }
            };
        }
        
        private static Camera GetMainCamera()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var go = new GameObject("Main Camera") { tag = "MainCamera" };
                mainCamera = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }

            return mainCamera;
        }

        [ModuleInitialize]
        public static void InitTest()
        {
            Log.ErrorFormat("{0}:{1}", nameof(ModuleInitializer), nameof(InitTest));
        }
    }
}