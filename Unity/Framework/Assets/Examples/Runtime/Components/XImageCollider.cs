using Framework.Core;
using UnityEngine;

namespace Examples {
    public class XImageCollider : XImage {
        [SerializeField]
        private new Collider2D collider2D;

        public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
        {
            if (collider2D != null)
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, eventCamera, out var localPoint))
                {
                    if (collider2D.OverlapPoint(localPoint))
                    {
                        return true;
                    }
                }
            }
            
            return base.IsRaycastLocationValid(screenPoint, eventCamera);
        }
    }
}