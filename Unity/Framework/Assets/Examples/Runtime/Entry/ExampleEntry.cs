using System.Collections;
using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.GameplayTags;
using UnityEngine;

namespace Examples
{
    public class ExampleEntry : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return Game.Instance.StartGame();
            PlayerLoopHelper.Init();
            GameEntry.net.Init(new Network());

            UIBGMaskManager.SetupInstance();
            CameraManager.SetupInstance();

            var mainCamera = GetMainCamera();
            
            var go = mainCamera.gameObject;
            go.AddComponent<CameraEffectHandler>();
            go.AddComponent<CameraCaptureHandler>();
            go.AddComponent<CameraHandler>().SetCameraType(CameraType.Scene);
            
            var uiCamera = GameEntry.ui.uiRoot.GetUICameraGameObject();
            uiCamera.AddComponent<CameraEffectHandler>();
            uiCamera.AddComponent<CameraCaptureHandler>();
            uiCamera.AddComponent<CameraHandler>().SetCameraType(CameraType.UI);

            var asset = GameEntry.assets.LoadAsset<GameplayTagAsset>("ScriptableAssets/GameplayTagAsset.asset");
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
            Destroy(gameObject);
        }

        private static Camera GetMainCamera()
        {
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                var go = new GameObject("Main Camera") {tag = "MainCamera"};
                mainCamera = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }

            return mainCamera;
        }
    }
}