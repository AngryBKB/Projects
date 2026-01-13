using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.GameplayTags;
using Newtonsoft.Json;
using UnityEngine;
using Framework.Core.Game;
using Framework.Initialize;
using Framework.Logger;
using Framework.Pool;

namespace Examples
{
    public class ExampleEntry : GameEntry
    {
        protected override IEnumerator Start()
        {
            yield return base.Start();

            var type = typeof(PlayerLoopHelper);
            type.InvokeMember("Init", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, null, null);
            
            net.Init(new Network());

            var l = ListPool<int>.Get();
            l.Add(1);
            
            var s = JsonConvert.SerializeObject(l);
            ListPool<int>.Release(l);

            l = JsonConvert.DeserializeObject<List<int>>(s);
            ListPool<int>.Release(l);
            
            SingletonCreator.Setup();
            ModelRendererPool.SetupInstance();
            UIBGMaskManager.SetupInstance();
            CameraManager.SetupInstance();
            LightManager.SetupInstance();
            NetworkDiscoveryLockstep.SetupInstance();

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
            
            var uiCamera = ui.uiRoot.GetUICameraGameObject();
            uiCamera.AddComponent<CameraEffectHandler>();
            uiCamera.AddComponent<CameraCaptureHandler>();
            
            cameraHandler = uiCamera.AddComponent<CameraHandler>();
            cameraHandler.SetCameraType(CameraType.UI);

            var asset = Assets.current.LoadAsset<GameplayTagAsset>("ScriptableAssets/GameplayTagAsset.asset");
            GameplayTagsManager.Instance.Init(asset.Cast<GameplayTagAsset>());
            asset.Release();
            
            // var keys = new string[]
            // {
            //     RedDotKey.MainRedPanelView,
            //     RedDotKey.MainRedPanelPage1,
            //     RedDotKey.MainRedPanelPage2,
            // };
            
            RedDotSystem.Instance.InitNode(GameplayTag.RequestGameplayTag("RedDot"));
            go = new GameObject(nameof(EntitySystemUpdater));
            go.AddComponent<EntitySystemUpdater>();

            yield return procedure.Change<InitProcedure>();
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
            Log.Error(1);
        }
    }
}