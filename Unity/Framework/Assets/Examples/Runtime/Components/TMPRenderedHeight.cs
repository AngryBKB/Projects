using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace Examples
{
    [ExecuteAlways]
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class TMPRenderedHeight : UIBehaviour, ILayoutElement
    {
        private TextMeshProUGUI tmp;
        private float height = -1f;
        private bool updating;

        public float minWidth => -1;
        public float preferredWidth => -1;
        public float flexibleWidth => -1;
        public float minHeight => -1;
        public float flexibleHeight => -1;
        public int layoutPriority => 1;

        public float preferredHeight => height > 0.01f ? height : -1f;

        protected override void OnEnable()
        {
            base.OnEnable();
            tmp = GetComponent<TextMeshProUGUI>();
            TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
            Measure();
            LayoutRebuilder.MarkLayoutForRebuild(tmp.rectTransform);
        }

        protected override void OnDisable()
        {
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
            height = -1f;
            base.OnDisable();
        }

        public void CalculateLayoutInputHorizontal()
        {
        }

        public void CalculateLayoutInputVertical()
        {
            if (tmp == null)
            {
                tmp = GetComponent<TextMeshProUGUI>();
            }

            float rendered = tmp != null ? tmp.renderedHeight : 0f;
            if (rendered > 0.01f)
            {
                height = rendered;
            }
        }

        private void LateUpdate()
        {
            if (height > 0.01f || tmp == null)
            {
                return;
            }

            Measure();
            if (height > 0.01f)
            {
                LayoutRebuilder.MarkLayoutForRebuild(tmp.rectTransform);
            }
        }

        private void OnTextChanged(Object obj)
        {
            if (updating || tmp == null || obj != tmp)
            {
                return;
            }

            float rendered = tmp.renderedHeight;
            if (rendered <= 0.01f || Mathf.Abs(height - rendered) <= 0.01f)
            {
                return;
            }

            height = rendered;
            LayoutRebuilder.MarkLayoutForRebuild(tmp.rectTransform);
        }

        private void Measure()
        {
            if (tmp == null || updating || string.IsNullOrEmpty(tmp.text))
            {
                return;
            }

            if (tmp.renderedHeight > 0.01f)
            {
                height = tmp.renderedHeight;
                return;
            }

            var rectTransform = tmp.rectTransform;
            var group = rectTransform.parent != null ? rectTransform.parent.GetComponent<VerticalLayoutGroup>() : null;
            var fitter = GetComponent<ContentSizeFitter>();
            bool restoreGroup = group != null && group.childControlHeight;
            bool restoreFitter = fitter != null && fitter.enabled;
            if (restoreGroup)
            {
                group.childControlHeight = false;
            }

            if (restoreFitter)
            {
                fitter.enabled = false;
            }

            updating = true;
            rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 100000f);
            tmp.ForceMeshUpdate(true);
            if (tmp.renderedHeight > 0.01f)
            {
                height = tmp.renderedHeight;
            }

            updating = false;
            if (restoreGroup)
            {
                group.childControlHeight = true;
            }

            if (restoreFitter)
            {
                fitter.enabled = true;
            }
        }
    }
}
