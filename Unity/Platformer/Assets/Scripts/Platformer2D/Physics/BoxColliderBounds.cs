using UnityEngine;

namespace Platformer2D
{ 
    public struct BoxColliderBounds
    {
        public float top { get; private set; }
        public float bottom { get; private set; }
        public float left { get; private set; }
        public float right { get; private set; }
        public float height { get; private set; }
        public float width { get; private set; }

        public Vector2 topLeftCorner;
        public Vector2 topRightCorner;
        public Vector2 bottomLeftCorner;
        public Vector2 bottomRightCorner;

        private BoxCollider2D boxCollider;

        public void Init(BoxCollider2D collider)
        {
            boxCollider = collider;
            var boxOffset = boxCollider.offset;
            var boxSize = boxCollider.size;

            top = boxOffset.y + boxSize.y / 2;
            bottom = boxOffset.y - boxSize.y / 2;
            left = boxOffset.x - boxSize.x / 2;
            right = boxOffset.x + boxSize.x / 2;
        }

        public void TransformBounds(Transform transform)
        {
            topLeftCorner.x = left;
            topLeftCorner.y = top;
            topLeftCorner = transform.TransformPoint(topLeftCorner);

            topRightCorner.x = right;
            topRightCorner.y = top;
            topRightCorner = transform.TransformPoint(topRightCorner);

            bottomLeftCorner.x = left;
            bottomLeftCorner.y = bottom;
            bottomLeftCorner = transform.TransformPoint(bottomLeftCorner);

            bottomRightCorner.x = right;
            bottomRightCorner.y = bottom;
            bottomRightCorner = transform.TransformPoint(bottomRightCorner);

            width = Vector2.Distance(bottomLeftCorner, bottomRightCorner);
            height = Vector2.Distance(bottomLeftCorner, topLeftCorner);
        }

        public void DrawDebug()
        {
            var color = Color.cyan;
            Debug.DrawLine(topLeftCorner, topRightCorner, color);
            Debug.DrawLine(topRightCorner, bottomRightCorner, color);
            Debug.DrawLine(bottomRightCorner, bottomLeftCorner, color);
            Debug.DrawLine(bottomLeftCorner, topLeftCorner, color);
        }
    }
}