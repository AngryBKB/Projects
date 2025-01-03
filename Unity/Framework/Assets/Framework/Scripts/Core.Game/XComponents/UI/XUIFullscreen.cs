using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class XUIFullscreen : UIBehaviour, ILayoutSelfController
    {
        private Vector2 size;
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

        protected override void Awake()
        {
            base.Awake();
            size = UIRoot.GetMatchedScreenSize();
        }

        #if UNITY_EDITOR
        protected override void OnValidate()
        {
            SetDirty();
        }

        protected override void Reset()
        {
            base.Reset();
            SetDirty();
        }
#endif

        protected override void OnEnable()
        {
            base.OnEnable();
            tracker.Add(this, rectTransform, DrivenTransformProperties.All);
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

            Identity();
            LayoutRebuilder.MarkLayoutForRebuild(rectTransform);
        }
    }
}