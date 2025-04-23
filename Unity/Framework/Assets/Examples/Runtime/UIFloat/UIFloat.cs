using Framework.Core.Game;
using Framework.Logger;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class UIFloat : MonoBehaviour
    {
        public Transform target;
        public Camera viewCam;
        public ModeType modeType = ModeType.TwoD;

        public Vector3 targetOffset = Vector3.zero;
        public Vector2 screenOffset = Vector3.zero;

        private Vector3 rawOffset = Vector3.zero;

        private RectTransform cachedTransform;
        private Vector2 canvasResolution;

        private void Awake()
        {
            cachedTransform = (RectTransform)transform;
            var canvas = GetComponentInParent<Canvas>();
            canvas = canvas.rootCanvas;
            var canvasScaler = canvas.GetComponent<CanvasScaler>();
            canvasResolution = canvasScaler.referenceResolution;
        }

        public void Setup()
        {
            CalculateOffset();
        }

        public void SetTarget(Transform t)
        {
            target = t;
            CalculateOffset();
        }

        public void SetTargetOffset(Vector3 offset)
        {
            targetOffset = offset;
            CalculateOffset();
        }

        public void SetScreenOffset(Vector2 offset)
        {
            screenOffset = offset;
            CalculateOffset();
        }

        public void ScreenResolutionChanged()
        {
            CalculateOffset();
        }

        private void CalculateOffset()
        {
            rawOffset = targetOffset;
            if (target != null)
            {
                var meshFilter = target.GetComponent<MeshFilter>();
                if (meshFilter != null && meshFilter.sharedMesh != null)
                {
                    rawOffset.y += meshFilter.sharedMesh.bounds.size.y * target.localScale.y / 2f;
                }
            }
        }

        public virtual void OnUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector2 uiPos;
            if (modeType == ModeType.TwoD)
            {
                var screenPos = viewCam.WorldToScreenPoint(target.position + rawOffset);
                uiPos = ScreenToUIPos(screenPos);
            }
            else
            {
                Log.Error("Not Implemented");
                uiPos = Vector2.zero;
            }

            cachedTransform.anchoredPosition = uiPos;
        }

        private Vector2 ScreenToUIPos(Vector2 screenPos)
        {
            var width = Screen.width;
            var height = Screen.height;
            
            screenPos -= new Vector2(width / 2f, height / 2f);
            screenPos.x *= canvasResolution.x / width;
            screenPos.y *= canvasResolution.y / height;
            screenPos += screenOffset;
            
            return screenPos;
        }
    }
}