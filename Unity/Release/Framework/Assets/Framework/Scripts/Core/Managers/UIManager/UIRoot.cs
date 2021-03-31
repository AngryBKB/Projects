using System.Collections.Generic;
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
        public const float OrthographicSize = 5;
        public static readonly string[] UiPanelNames = {"Back", "Main", "Top"};

        public Canvas backCanvas;
        public Canvas frontCanvas;
        public Canvas uiCanvas;
        public Camera uiCamera;
        public EventSystem eventSystem;

        public readonly Dictionary<string, RectTransform> panels = new Dictionary<string, RectTransform>();

        private float m_Offset;

        public float offset
        {
            get { return m_Offset; }
            set
            {
                if (Mathf.Approximately(m_Offset, value))
                {
                    return;
                }

                m_Offset = value;
                foreach (var panel in panels.Values)
                {
                    panel.offsetMin = new Vector2(m_Offset, 0);
                    panel.offsetMax = new Vector2(-m_Offset, 0);
                }
            }
        }

        public Transform GetPanel(string panelName)
        {
            return panels.TryGetValue(panelName, out var panel) ? panel : uiCanvas.transform;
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
            uiCamera.farClipPlane = 200;
            uiCamera.allowHDR = false;
            uiCamera.allowMSAA = false;
            uiCamera.useOcclusionCulling = false;
            root.uiCamera = uiCamera;

            var uiLayer = LayerMask.NameToLayer("UI");
            var uiCanvas = new GameObject("UI Canvas") {layer = uiLayer}.AddComponent<Canvas>();
            uiCanvas.SetParent(root.transform, false);
            uiCanvas.renderMode = RenderMode.ScreenSpaceCamera;
            uiCanvas.worldCamera = uiCamera;
            uiCanvas.planeDistance = 100;
            root.uiCanvas = uiCanvas;

            var scaler = uiCanvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(DesignWidth, DesignHeight);

            var raycaster = uiCanvas.gameObject.AddComponent<GraphicRaycaster>();
            raycaster.ignoreReversedGraphics = false;

            foreach (var name in UiPanelNames)
            {
                var panel = new GameObject(name) {layer = uiLayer}.AddComponent<RectTransform>();
                panel.SetParent(uiCanvas.transform, false);
                panel.anchorMin = Vector2.zero;
                panel.anchorMax = Vector2.one;
                panel.offsetMin = Vector2.zero;
                panel.offsetMax = Vector2.zero;
                root.panels.Add(name, panel);
            }

            return root;
        }
    }
}