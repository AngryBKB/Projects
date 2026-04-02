using System;
using Framework.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Examples
{
    [DisallowMultipleComponent]
    public abstract class UIBGMask : MonoBehaviour
    {
        [SerializeField]
        private Canvas canvas;
        
        [SerializeField]
        private UnityEvent onClicked;

        protected UIBGMaskHandler handler;

        protected virtual void Awake()
        {
            if (canvas == null)
            {
                canvas = GetComponent<Canvas>();
            }

            if (TryGetComponent(out ISortingOrderChangeable changeable))
            {
                var changedEvent = changeable.GetSortingOrderChangedEvent();
                if (changedEvent != null)
                {
                    changedEvent.AddListener(OnCanvasSortingOrderChanged);
                }
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (canvas == null)
            {
                canvas = GetComponent<Canvas>();
            }
        }
#endif

        private void OnEnable()
        {
            UIBGMaskManager.Add(this);
        }

        public virtual void OnSetup(UIBGMaskHandler inHandler)
        {
            handler = inHandler;
        }
        
        public virtual void OnActive()
        {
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

        public virtual void OnDeactive()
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

        public void AddOnClick(UnityAction action)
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