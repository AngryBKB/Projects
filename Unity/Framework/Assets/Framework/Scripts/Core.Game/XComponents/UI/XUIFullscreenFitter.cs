using System;
using UnityEngine;

namespace Framework.Core.Game
{
    //Referenced UXTool
    public class XUIFullscreenFitter : MonoBehaviour
    {
        [SerializeField]
        private FitMode mode = FitMode.Size;
        
        private RectTransform rectTransform;
        private Transform parent;
        private RectTransform canvasTransform;
        private float originWidth;
        private float originHeight;

        public enum FitMode
        {
            Size,
            Scale,
        }
        
        private void Awake()
        {
            rectTransform = (RectTransform)transform;
            parent = rectTransform.parent;
            if (parent == null)
            {
                return;
            }
            
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                canvas = canvas.rootCanvas;
                canvasTransform = (RectTransform)canvas.transform;
            }

            var rect = rectTransform.rect;
            originWidth = rect.width;
            originHeight = rect.height;
            
            var half = new Vector2(0.5f, 0.5f);
            rectTransform.anchorMin = half;
            rectTransform.anchorMax = half;
        }

        private void OnEnable()
        {
            DoFit();
        }

        private void DoFit()
        {
            if (canvasTransform == null || parent == null)
            {
                return;
            }

            var localPosition = parent.InverseTransformPoint(canvasTransform.position);
            var centerOffset = (Vector2)(localPosition - rectTransform.localPosition);

            var canvasRect = canvasTransform.rect;
            var canvasRectHalf = new Vector2(canvasRect.width, canvasRect.height) * 0.5f;

            var scale = 1f;
            var pivot = rectTransform.pivot;
            CompareBorder(originWidth * (1 - pivot.x), canvasRectHalf.x - centerOffset.x, ref scale);
            CompareBorder(originWidth * pivot.x, canvasRectHalf.x + centerOffset.x, ref scale);
            CompareBorder(originHeight * (1 - pivot.y), canvasRectHalf.y - centerOffset.y, ref scale);
            CompareBorder(originHeight * pivot.y, canvasRectHalf.y + centerOffset.y, ref scale);

            switch (mode)
            {
                case FitMode.Size:
                    rectTransform.sizeDelta = new Vector2(originWidth, originHeight) * scale;
                    break;
                case FitMode.Scale:
                    rectTransform.localScale = new Vector3(scale, scale, 1);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        private static void CompareBorder(float selfRectValue, float canvasRectValue, ref float scale)
        {
            if (selfRectValue < canvasRectValue && selfRectValue != 0)
            {
                var tmpScale = canvasRectValue / selfRectValue;
                if (scale < tmpScale)
                {
                    scale = tmpScale;
                }
            }
        }
    }
}