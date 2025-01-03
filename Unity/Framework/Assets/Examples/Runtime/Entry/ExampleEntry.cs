using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.GameplayTags;
using Newtonsoft.Json;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class ExampleEntry : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return GameApplication.Instance.StartGame();
            yield return GameEntry.Init();
            
            var type = typeof(PlayerLoopHelper);
            type.InvokeMember("Init", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.InvokeMethod, null, null, null);
            
            GameEntry.net.Init(new Network());

            var s = JsonConvert.SerializeObject(new List<int>());
            JsonConvert.DeserializeObject<List<int>>(s);
            
            SingletonCreator.Setup();
            ModelRendererPool.SetupInstance();
            UIBGMaskManager.SetupInstance();
            CameraManager.SetupInstance();
            LightManager.SetupInstance();

            var go = new GameObject(nameof(Light));
            var cachedLight = go.AddComponent<Light>();
            cachedLight.type = LightType.Directional;
            cachedLight.shadows = LightShadows.Soft;

            go.AddComponent<LightProxy>();

            var mainCamera = GetMainCamera();
            
            go = mainCamera.gameObject;
            go.AddComponent<CameraEffectHandler>();
            go.AddComponent<CameraCaptureHandler>();
            var cameraHandler = go.AddComponent<CameraHandler>();
            cameraHandler.SetCameraType(CameraType.Scene);
            
            var uiCamera = GameEntry.ui.uiRoot.GetUICameraGameObject();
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

            yield return GameEntry.procedure.Change<InitProcedure>();
            GameApplication.events.Dispatch(GameEventType.InitFinish);
            Destroy(gameObject);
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
    }
}