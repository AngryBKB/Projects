using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.Core
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class UIRoot : MonoBehaviour
    {
        public const float DesignWidth = 1280f;
        public const float DesignHeight = 720f;
        public const float OrthographicSize = 5;
        public static readonly string[] PanelNames = {"Back", "Main", "Top"};

        public Canvas canvas;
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
            panels.TryGetValue(panelName, out var panel);
            return panel;
        }

        public static UIRoot CreateUIRoot()
        {
            var root = new GameObject("UI Root").AddComponent<UIRoot>();

            var eventSystem = new GameObject("EventSystem").AddComponent<EventSystem>();
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
            eventSystem.transform.SetParent(root.transform, false);
            root.eventSystem = eventSystem;

            var uiCamera = new GameObject("UI Camera").AddComponent<Camera>();
            var cameraTransform = uiCamera.transform;
            cameraTransform.SetParent(root.transform, false);
            cameraTransform.localPosition = new Vector3(0, 0, -100);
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
            var canvas = new GameObject("Canvas") {layer = uiLayer}.AddComponent<Canvas>();
            canvas.transform.SetParent(root.transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = uiCamera;
            canvas.planeDistance = 100;
            root.canvas = canvas;

            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(DesignWidth, DesignHeight);

            var raycaster = canvas.gameObject.AddComponent<GraphicRaycaster>();
            raycaster.ignoreReversedGraphics = false;

            foreach (var name in PanelNames)
            {
                var panel = new GameObject(name) {layer = uiLayer}.AddComponent<RectTransform>();
                panel.SetParent(canvas.transform, false);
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