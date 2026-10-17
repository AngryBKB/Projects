using Framework.Core.Game;
using UnityEngine;

namespace Examples {
    public class XImageCollider : XImage
    {
        [SerializeField]
        private Collider2D cachedCollider;

        public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (cachedCollider != null)
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var localPoint))
                {
                    localPoint = rectTransform.TransformPoint(localPoint);
                    if (cachedCollider.OverlapPoint(localPoint))
                    {
                        return true;
                    }
                }
            }

            return base.IsRaycastLocationValid(screenPoint, eventCamera);
        }
    }
}