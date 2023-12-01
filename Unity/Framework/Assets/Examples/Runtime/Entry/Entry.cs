using System.Collections;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class Entry : MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return Game.Instance.StartGame();

            var go = new GameObject(nameof(UIBGMaskManager));
            go.AddComponent<UIBGMaskManager>();

            go = new GameObject(nameof(CameraManager));
            go.AddComponent<CameraManager>();
            
            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                go = mainCamera.gameObject;
                go.AddComponent<CameraEffectHandler>();
                go.AddComponent<CameraCaptureHandler>();
                go.AddComponent<CameraHandler>().SetCameraType(CameraType.Scene);
            }
            
            var uiCamera = GameEntry.ui.uiRoot.uiCamera.gameObject;
            uiCamera.AddComponent<CameraEffectHandler>();
            uiCamera.AddComponent<CameraCaptureHandler>();
            uiCamera.AddComponent<CameraHandler>().SetCameraType(CameraType.UI);

            yield return GameEntry.procedure.Change<InitProcedure>();
            Destroy(gameObject);
        }
    }
}