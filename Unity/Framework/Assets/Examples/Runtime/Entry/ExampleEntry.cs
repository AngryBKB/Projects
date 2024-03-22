using System.Collections;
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

            var go = new GameObject(nameof(UIBGMaskManager));
            go.AddComponent<UIBGMaskManager>();

            go = new GameObject(nameof(CameraManager));
            go.AddComponent<CameraManager>();
            
            var mainCamera = Camera.main;
            if (mainCamera == null)
            {
                go = new GameObject("Main Camera");
                mainCamera = go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            
            go = mainCamera.gameObject;
            go.AddComponent<CameraEffectHandler>();
            go.AddComponent<CameraCaptureHandler>();
            go.AddComponent<CameraHandler>().SetCameraType(CameraType.Scene);
            
            var uiCamera = GameEntry.ui.uiRoot.GetUICamera().gameObject;
            uiCamera.AddComponent<CameraEffectHandler>();
            uiCamera.AddComponent<CameraCaptureHandler>();
            uiCamera.AddComponent<CameraHandler>().SetCameraType(CameraType.UI);

            var asset = GameEntry.assets.LoadAsset<GameplayTagAsset>("ScriptableAssets/GameplayTagAsset.asset");
            GameplayTagsManager.Instance.Init(asset.asset as GameplayTagAsset);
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
    }
}