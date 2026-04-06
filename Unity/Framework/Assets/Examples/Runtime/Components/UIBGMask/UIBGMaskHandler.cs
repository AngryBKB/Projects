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

        private void Awake()
        {
            cachedGameObject = gameObject;
            cachedGameObject.layer = LayerMask.NameToLayer("UI");
            cachedTransform = cachedGameObject.AddComponent<RectTransform>();
            
            canvas = cachedGameObject.AddComponent<Canvas>();
            canvas.vertexColorAlwaysGammaSpace = true;

            cachedGameObject.AddComponent<GraphicRaycaster>();
            
            cachedTransform.SetParent(transform);
            cachedTransform.sizeDelta = UIRoot.GetMatchedScreenSize();

            image = cachedGameObject.AddComponent<XRawImage>();
            canvasGroup = cachedGameObject.AddComponent<CanvasGroup>();

            button = cachedGameObject.AddComponent<XButton>();
            button.enableSound = false;
            button.transition = Selectable.Transition.None;
            button.navigation = new Navigation() { mode = Navigation.Mode.None };

            cachedGameObject.SetActive(false);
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
            cachedGameObject.SetActive(active);
        }
    }
}