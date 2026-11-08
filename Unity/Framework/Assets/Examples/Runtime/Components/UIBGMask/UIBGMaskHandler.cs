using Framework.Core;
using UnityEngine;
using UnityEngine.UI;
using Framework.Core.Game;

namespace Examples
{
    public class UIBGMaskHandler : MonoBehaviour
    {
        public Canvas canvas { get; private set; }
        public GameObject cachedGameObject { get; private set; }
        public RectTransform cachedTransform { get; private set; }
        public XRawImage image { get; private set; }
        public CanvasGroup canvasGroup { get; private set; }
        public XButton button { get; private set; }

        private Vector2Int lastScreenSize;

        private void Awake()
        {
            cachedGameObject = gameObject;
            cachedGameObject.layer = LayerMask.NameToLayer("UI");
            cachedTransform = cachedGameObject.AddComponent<RectTransform>();
            
            canvas = cachedGameObject.AddComponent<Canvas>();
            canvas.vertexColorAlwaysGammaSpace = true;

            // 和 UI 根保持同一种渲染模式，避免 Overlay 与 ScreenSpaceCamera 混用时
            // sortingOrder 不可比、遮罩盖到 UI 上面的问题。
            var uiRoot = FindObjectOfType<UIRoot>();
            if (uiRoot != null && uiRoot.GetUICamera() != null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = uiRoot.GetUICamera();
                canvas.planeDistance = UIRoot.firstDesignLayer.planeDistance;
            }

            cachedGameObject.AddComponent<GraphicRaycaster>();

            image = cachedGameObject.AddComponent<XRawImage>();
            canvasGroup = cachedGameObject.AddComponent<CanvasGroup>();

            button = cachedGameObject.AddComponent<XButton>();
            button.enableSound = false;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation() { mode = Navigation.Mode.None };

            RefreshSize();
            GameApplication.eventBus.Subscribe<ScreenResolutionChangedEvent>(OnScreenResolutionChanged);
            cachedGameObject.SetActive(false);
        }

#if UNITY_EDITOR
        private void LateUpdate()
        {
            // 编辑器里拖动 Game 视图不会走 SetScreenResolution，这里兜底。
            RefreshSize();
        }
#endif

        private void OnDestroy()
        {
            GameApplication.eventBus.Unsubscribe<ScreenResolutionChangedEvent>(OnScreenResolutionChanged);
        }

        private void OnScreenResolutionChanged(in ScreenResolutionChangedEvent arg)
        {
            RefreshSize(true);
        }

        private void RefreshSize(bool force = false)
        {
            var screenSize = new Vector2Int(Screen.width, Screen.height);
            if (!force && screenSize == lastScreenSize)
            {
                return;
            }

            lastScreenSize = screenSize;
            cachedTransform.sizeDelta = UIRoot.GetMatchedScreenSize();
        }

        public void SetSortingOrder(int sortingOrder)
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = sortingOrder;
        }
        
        public void SetParent(Transform parent, bool worldPositionStays = false)
        {
            cachedTransform.SetParent(parent, worldPositionStays);
        }

        public void SetActive(bool active)
        {
            if (active)
            {
                RefreshSize();
            }

            cachedGameObject.SetActive(active);
        }
    }
}
