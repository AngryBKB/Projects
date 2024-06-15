using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public class UIRoot : MonoBehaviour
    {
        public const float DesignWidth = 1280;
        public const float DesignHeight = 720;
        public const float DesignAspect = DesignWidth / DesignHeight;
        public const float OrthographicSize = 5;
        public const float FOV = 60;
        
        public static readonly List<UICanvas> DesignCanvases = new List<UICanvas>()
        {
            new UICanvas()
            {
                name = "Back Canvas",
                planeDistance = 200,
                sortingOrder = 0,
                layers = new List<UILayer>()
                {
                    new UILayer()
                    {
                        name = "Back",
                    },
                    new UILayer()
                    {
                        name = "Main",
                    },
                    new UILayer()
                    {
                        name = "Top",
                    },
                },
            },
            new UICanvas()
            {
                name = "UI Canvas",
                planeDistance = 150,
                sortingOrder = 10000,
                layers = new List<UILayer>()
                {
                    new UILayer()
                    {
                        name = "Back",
                    },
                    new UILayer()
                    {
                        name = "Main",
                    },
                    new UILayer()
                    {
                        name = "Top",
                    },
                },
            },
            new UICanvas()
            {
                name = "Front Canvas",
                planeDistance = 100,
                sortingOrder = 20000,
                layers = new List<UILayer>()
                {
                    new UILayer()
                    {
                        name = "Back",
                    },
                    new UILayer()
                    {
                        name = "Main",
                    },
                    new UILayer()
                    {
                        name = "Top",
                    },
                },
            },
        };

        [SerializeField]
        private Camera uiCamera;
        
        [SerializeField]
        private EventSystem eventSystem;

        public Camera GetUICamera()
        {
            return uiCamera;
        }

        public EventSystem GetEventSystem()
        {
            return eventSystem;
        }

        public static UIRoot CreateUIRoot()
        {
            var go = new GameObject("UI Root");
            var root = go.AddComponent<UIRoot>();

            var eventSystem = new GameObject("EventSystem").AddComponent<EventSystem>();
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
            eventSystem.transform.SetParent(root.transform, false);
            root.eventSystem = eventSystem;

            var uiCamera = new GameObject("UI Camera").AddComponent<Camera>();
            uiCamera.SetParent(root.transform, false);
            uiCamera.SetLocalPosition(0, 0, -100);
            uiCamera.cullingMask = LayerMask.GetMask("UI");
            uiCamera.clearFlags = CameraClearFlags.Depth;
            uiCamera.backgroundColor = Color.clear;
            uiCamera.depth = 100;
            uiCamera.orthographic = true;
            uiCamera.orthographicSize = OrthographicSize;
            uiCamera.fieldOfView = FOV;
            uiCamera.farClipPlane = 200;
            uiCamera.allowHDR = false;
            uiCamera.allowMSAA = false;
            uiCamera.useOcclusionCulling = false;
            root.uiCamera = uiCamera;

            var layer = LayerMask.NameToLayer("UI");
            var count1 = DesignCanvases.Count;
            for (var i = 0; i < count1; i++)
            {
                var uiCanvas = DesignCanvases[i];
                var canvasName = uiCanvas.name;
                var canvas = new GameObject(canvasName) { layer = layer }.AddComponent<Canvas>();
                canvas.SetParent(root.transform, false);
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = uiCamera;
                canvas.planeDistance = uiCanvas.planeDistance;
                canvas.sortingOrder = uiCanvas.sortingOrder;

                var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(DesignWidth, DesignHeight);

                var raycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
                raycaster.ignoreReversedGraphics = false;

                var count2 = uiCanvas.layers.Count;
                for (var j = 0; j < count2; j++)
                {
                    var uiLayer = uiCanvas.layers[j];
                    var panel = new GameObject(uiLayer.name) { layer = layer }.AddComponent<RectTransform>();
                    panel.SetParent(canvas.transform, false);
                    panel.anchorMin = Vector2.zero;
                    panel.anchorMax = Vector2.one;
                    panel.offsetMin = Vector2.zero;
                    panel.offsetMax = Vector2.zero;
                }
            }

            return root;
        }
        
        public static Vector4 GetDefaultOffset()
        {
            //var screenAspect = (float)Screen.width / Screen.height;
            // if (Mathf.Approximately(screenAspect, DesignAspect))
            // {
            //     return Vector4.zero;
            // }
			
            var safeArea = Screen.safeArea;
            // if (safeArea.x == 0 && safeArea.y == 0 && 
            //     Mathf.Approximately(safeArea.width, Screen.width) &&
            //     Mathf.Approximately(safeArea.height, Screen.height))
            // {
            //     return Vector4.zero;
            // }

            var x = Mathf.Max(safeArea.x, Screen.width - safeArea.xMax);
            var left = x / Screen.width * DesignWidth;
            var right = left;//(Screen.width - safeArea.xMax) / Screen.width * UIRoot.DesignWidth;
            var bottom = 0;//Screen.safeArea.y / Screen.height * UIRoot.DesignHeight;
            var top = 0;//(Screen.height - safeArea.yMax) / Screen.height * UIRoot.DesignHeight;
            var vec = new Vector4(left, right, bottom, top);
            Log.Debug($"Default screen adapt: {vec}");
            return vec;
        }

        public static Vector2 GetScreenSize()
        {
            var size = new Vector2
            {
                x = DesignWidth,
                y = Mathf.Ceil(DesignWidth * ((float)Screen.height / Screen.width))
            };

            return size;
        }
    }
    
    public struct UICanvas
    {
        public string name;
        public float planeDistance;
        public int sortingOrder;
        public List<UILayer> layers;
    }

    public struct UILayer
    {
        public string name;
    }
}