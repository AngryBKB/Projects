using System;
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
        private UnityEvent onMaskClicked;

        private Action<int> setSortingOrderMethod;

        private void OnEnable()
        {
            UIBGMaskManager.Add(this);
        }
        
        public virtual void OnActive(UIBGMaskHandler handler)
        {
            var t = handler.cachedTransform;
            t.SetParent(transform.parent);
            t.SetSiblingIndex(transform.GetSiblingIndex());
            t.LocalIdentity();

            handler.SetSortingOrder(canvas.sortingOrder - 1);
            setSortingOrderMethod = handler.SetSortingOrder;
        }

        public virtual void OnDeactive(UIBGMaskHandler handler)
        {
            setSortingOrderMethod = null;
        }

        public void OnClicked()
        {
            if (onMaskClicked != null)
            {
                onMaskClicked.Invoke();
            }
        }

        public void AddOnClickedListener(UnityAction action)
        {
            onMaskClicked.AddListener(action);
        }

        public void OnCanvasSortingOrderChanged(int sortingOrder)
        {
            if (setSortingOrderMethod != null)
            {
                setSortingOrderMethod.Invoke(sortingOrder - 1);
            }
        }

        private void OnDisable()
        {
            UIBGMaskManager.Remove(this);
        }
    }
}