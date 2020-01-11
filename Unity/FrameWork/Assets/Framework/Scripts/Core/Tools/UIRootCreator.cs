using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.Core {
    public class UIRootCreator
    {
        public static Transform CreateUIRoot()
        {
            Transform root = new GameObject("UI Root").transform;

            Transform eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)).transform;
            eventSystem.transform.parent = root;
        
            Camera uiCamera = new GameObject("UI Camera").AddComponent<Camera>();
            uiCamera.transform.parent = root;
            uiCamera.clearFlags = CameraClearFlags.Depth;
            uiCamera.orthographic = true;
            uiCamera.orthographicSize = 5;

            var uiLayer = LayerMask.NameToLayer("UI");
            Canvas canvas = new GameObject("Canvas").AddComponent<Canvas>();
            canvas.gameObject.layer = uiLayer;
            canvas.transform.SetParent(root);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = uiCamera;

            CanvasScaler scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);

            GraphicRaycaster raycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
            raycaster.ignoreReversedGraphics = false;

            RectTransform back = new GameObject("Back").AddComponent<RectTransform>();
            back.gameObject.layer = uiLayer;
            back.SetParent(canvas.transform);
            back.localScale = Vector3.one;
            back.localPosition = Vector3.zero;
            back.anchorMin = Vector2.zero;
            back.anchorMax = Vector2.one;
            back.offsetMin = Vector2.zero;
            back.offsetMax = Vector2.zero;

            RectTransform main = new GameObject("Main").AddComponent<RectTransform>();
            main.gameObject.layer = uiLayer;
            main.SetParent(canvas.transform);
            main.localScale = Vector3.one;
            main.localPosition = Vector3.zero;
            main.anchorMin = Vector2.zero;
            main.anchorMax = Vector2.one;
            main.offsetMin = Vector2.zero;
            main.offsetMax = Vector2.zero;

            RectTransform top = new GameObject("Top").AddComponent<RectTransform>();
            top.gameObject.layer = uiLayer;
            top.SetParent(canvas.transform);
            top.localScale = Vector3.one;
            top.localPosition = Vector3.zero;
            top.anchorMin = Vector2.zero;
            top.anchorMax = Vector2.one;
            top.offsetMin = Vector2.zero;
            top.offsetMax = Vector2.zero;

            return root;
        }
    }
}
