using System.Collections.Generic;
using Framework.Logger;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public class UIRoot : MonoBehaviour
    {
        public const float DesignWidth = 1920;
        public const float DesignHeight = 1080;
        public const float DesignAspect = DesignWidth / DesignHeight;
        public const float OrthographicSize = 5;
        public const float FOV = 60;
        
        public static readonly List<UILayer> designLayers = new List<UILayer>()
        {
            new UILayer()
            {
                name = "Background",
                planeDistance = 250,
                sortingOrder = 0,
            },
            new UILayer()
            {
                name = "HUD",
                planeDistance = 200,
                sortingOrder = 5000,
            },
            new UILayer()
            {
                name = "Page",
                planeDistance = 150,
                sortingOrder = 10000,
            },
            new UILayer()
            {
                name = "Popup",
                planeDistance = 100,
                sortingOrder = 15000,
            },
            new UILayer()
            {
                name = "Overlay",
                planeDistance = 50,
                sortingOrder = 20000,
            },
        };

        public static IReadOnlyList<UILayer> DesignLayers
        {
            get
            {
                return designLayers;
            }
        }

        public static UILayer firstDesignLayer
        {
            get
            {
                return designLayers[0];
            }
        }

        public static UILayer lastDesignLayer
        {
            get
            {
                return designLayers[designLayers.Count - 1];
            }
        }

        [SerializeField]
        private Camera uiCamera;
        
        [SerializeField]
        private EventSystem eventSystem;

        [SerializeField]
        private Transform uiLayersRoot;

        public Camera GetUICamera()
        {
            return uiCamera;
        }

        public GameObject GetUICameraGameObject()
        {
            return uiCamera.gameObject;
        }

        public EventSystem GetEventSystem()
        {
            return eventSystem;
        }

        public Transform GetUILayersRoot()
        {
            return uiLayersRoot;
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
            uiCamera.SetLocalPosition(0, 0, -150);
            uiCamera.cullingMask = LayerMask.GetMask("UI");
            uiCamera.clearFlags = CameraClearFlags.Depth;
            uiCamera.backgroundColor = Color.clear;
            uiCamera.depth = 100;
            uiCamera.orthographic = true;
            uiCamera.orthographicSize = OrthographicSize;
            uiCamera.fieldOfView = FOV;
            uiCamera.farClipPlane = 300;
            uiCamera.allowHDR = false;
            uiCamera.allowMSAA = false;
            uiCamera.useOcclusionCulling = true;
            root.uiCamera = uiCamera;

            var additionalCameraData = uiCamera.GetUniversalAdditionalCameraData();
            additionalCameraData.renderType = CameraRenderType.Overlay;
            additionalCameraData.SetRenderer(1);
            additionalCameraData.renderShadows = false;

            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                additionalCameraData = mainCamera.GetUniversalAdditionalCameraData();
                if (additionalCameraData.renderType == CameraRenderType.Base)
                {
                    additionalCameraData.cameraStack.Add(uiCamera);
                }
            }
            
            var tmp = new GameObject("UI Layers");
            var layers = tmp.transform;
            root.uiLayersRoot = tmp.transform;
            root.uiLayersRoot.SetParent(root.transform, false);
            
            var layer = LayerMask.NameToLayer("UI");
            var count = designLayers.Count;
            for (var i = 0; i < count; i++)
            {
                var uiLayer = designLayers[i];
                var canvasName = uiLayer.name;
                go = new GameObject(canvasName) {layer = layer};

                var canvas = go.AddComponent<Canvas>();
                canvas.SetParent(layers, false);
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = uiCamera;
                canvas.planeDistance = uiLayer.planeDistance;
                canvas.sortingOrder = uiLayer.sortingOrder;
                canvas.vertexColorAlwaysGammaSpace = true;

                var scaler = go.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(DesignWidth, DesignHeight);
                scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                scaler.matchWidthOrHeight = GetMatchWidthOrHeight();
            }

            return root;
        }

        public static float GetMatchWidthOrHeight()
        {
            var aspect = SystemHelper.GetScreenAspect();
            if (aspect >= DesignAspect)
            {
                return 1;
            }

            return 0;
        }

        public static Vector4 GetDefaultOffset()
        {
            var safeArea = Screen.safeArea;
            var x = Mathf.Max(safeArea.x, Screen.width - safeArea.xMax);
            var screenSize = SystemHelper.GetScreenSize();
            var left = x / screenSize.x * GetMatchedScreenSize().x;
            var right = left;//(Screen.width - safeArea.xMax) / Screen.width * UIRoot.DesignWidth;
            var bottom = 0;//Screen.safeArea.y / Screen.height * UIRoot.DesignHeight;
            var top = 0;//(Screen.height - safeArea.yMax) / Screen.height * UIRoot.DesignHeight;
            var vec = new Vector4(left, right, bottom, top);
            Log.DebugFormat("Default screen adapt: {0}", vec);
            return vec;
        }

        public static Vector2 GetMatchedScreenSize()
        {
            Vector2 size;
            var matchWidthOrHeight = GetMatchWidthOrHeight();
            var screenSize = SystemHelper.GetScreenSize();
            if (matchWidthOrHeight == 0)
            {
                size = new Vector2
                {
                    x = DesignWidth, y = Mathf.Ceil(DesignWidth * screenSize.y / screenSize.x)
                };
            }
            else
            {
                size = new Vector2
                {
                    x = Mathf.Ceil(DesignHeight * screenSize.x / screenSize.y), y = DesignHeight,
                };
            }

            return size;
        }
        
        public static int FindLayerIndex(string layerName)
        {
            var count = designLayers.Count;
            for (var i = 0; i < count; i++)
            {
                var layer = designLayers[i];
                if (layer.name == layerName)
                {
                    return i;
                }
            }
            
            return -1;
        }

        public static string GetLayerNameByIndex(int index)
        {
            if (index >= 0 && index < designLayers.Count)
            {
                return designLayers[index].name;
            }
            
            return string.Empty;
        }
    }
    
    public struct UILayer
    {
        public string name;
        public float planeDistance;
        public int sortingOrder;
    }
}