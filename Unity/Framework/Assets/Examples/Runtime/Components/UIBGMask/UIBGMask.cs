using Framework.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Examples
{
    public abstract class UIBGMask : MonoBehaviour
    {
        [SerializeField]
        private Canvas canvas;
        
        [SerializeField]
        private UnityEvent onClicked;

        protected UIBGMaskHandler handler;

        private void Awake()
        {
            if (canvas == null)
            {
                canvas = GetComponent<Canvas>();
            }

            var changeable = GetComponent<ISortingOrderChangeable>();
            if (changeable != null)
            {
                var changedEvent = changeable.GetSortingOrderChangedEvent();
                if (changedEvent != null)
                {
                    changedEvent.AddListener(OnCanvasSortingOrderChanged);
                }
            }
        }

        private void OnEnable()
        {
            UIBGMaskManager.Add(this);
        }
        
        public virtual void OnActive(UIBGMaskHandler inHandler)
        {
            handler = inHandler;
            
            var t = handler.cachedTransform;
            var nowParent = t.parent;
            var newParent = transform.parent;

            int siblingIndex;
            if (nowParent != newParent)
            {
                t.SetParent(newParent);
                siblingIndex = transform.GetSiblingIndex();
            }
            else
            {
                var nowSiblingIndex = t.GetSiblingIndex();
                var newSiblingIndex = transform.GetSiblingIndex();
                if (nowSiblingIndex < newSiblingIndex)
                {
                    siblingIndex = newSiblingIndex - 1;
                }
                else
                {
                    siblingIndex = newSiblingIndex;
                }
            }

            t.SetSiblingIndex(siblingIndex);
            t.LocalIdentity();

            handler.SetSortingOrder(canvas.sortingOrder - 1);
        }

        public virtual void OnDeactive(UIBGMaskHandler inHandler)
        {
            handler = null;
        }

        public void OnClicked()
        {
            if (onClicked != null)
            {
                onClicked.Invoke();
            }
        }

        public void AddOnListener(UnityAction action)
        {
            onClicked.AddListener(action);
        }

        public void OnCanvasSortingOrderChanged(int sortingOrder)
        {
            if (handler != null)
            {
                handler.SetSortingOrder(sortingOrder - 1);
            }
        }

        private void OnDisable()
        {
            UIBGMaskManager.Remove(this);
        }
    }
}