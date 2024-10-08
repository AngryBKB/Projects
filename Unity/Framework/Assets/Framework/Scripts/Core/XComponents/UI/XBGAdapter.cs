using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.Core
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class XBGAdapter : UIBehaviour, ILayoutSelfController
    {
        public Vector2 size = new Vector2(UIRoot.DesignWidth, 960);
        
        private DrivenRectTransformTracker tracker;

        private static readonly Vector2 half = new Vector2(0.5f, 0.5f);
        
        private RectTransform rect;

        private RectTransform rectTransform
        {
            get
            {
                if (rect == null)
                {
                    rect = GetComponent<RectTransform>();
                }

                return rect;
            }
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            tracker.Add(this, rectTransform, DrivenTransformProperties.All);
            Identity();
            SetDirty();
        }

        private void Identity()
        {
            rectTransform.pivot = half;
            rectTransform.anchorMax = half;
            rectTransform.anchorMin = half;
            rectTransform.LocalIdentity();
        }

        public void SetLayoutHorizontal()
        {
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
        }

        public void SetLayoutVertical()
        {
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
        }

        protected override void OnDisable()
        {
            tracker.Clear();
            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
            base.OnDisable();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            Identity();
        }

        private void SetDirty()
        {
            if (!IsActive())
            {
                return;
            }

            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            SetDirty();
        }
#endif
    }
}