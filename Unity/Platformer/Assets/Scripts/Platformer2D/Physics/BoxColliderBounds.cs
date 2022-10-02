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

        public Vector2 leftTopCorner;
        public Vector2 rightTopCorner;
        public Vector2 leftBottomCorner;
        public Vector2 rightBottomCorner;

        public Vector2 leftCenter => (leftBottomCorner + leftTopCorner) / 2;
        public Vector2 rightCenter => (rightBottomCorner + rightTopCorner) / 2;
        public Vector2 bottomCenter => (leftBottomCorner + rightBottomCorner) / 2;
        public Vector2 topCenter => (leftTopCorner + rightTopCorner) / 2;

        private BoxCollider2D boxCollider;
        private Transform transform;

        public void Init(BoxCollider2D inBoxCollider, Transform inTransform)
        {
            boxCollider = inBoxCollider;
            transform = inTransform;
            TransformBounds();
        }

        public void TransformBounds()
        {
            var boxOffset = boxCollider.offset;
            var boxSize = boxCollider.size;

            top = boxOffset.y + boxSize.y / 2;
            bottom = boxOffset.y - boxSize.y / 2;
            left = boxOffset.x - boxSize.x / 2;
            right = boxOffset.x + boxSize.x / 2;
            
            leftTopCorner.x = left;
            leftTopCorner.y = top;
            leftTopCorner = transform.TransformPoint(leftTopCorner);

            rightTopCorner.x = right;
            rightTopCorner.y = top;
            rightTopCorner = transform.TransformPoint(rightTopCorner);

            leftBottomCorner.x = left;
            leftBottomCorner.y = bottom;
            leftBottomCorner = transform.TransformPoint(leftBottomCorner);

            rightBottomCorner.x = right;
            rightBottomCorner.y = bottom;
            rightBottomCorner = transform.TransformPoint(rightBottomCorner);

            width = Vector2.Distance(leftBottomCorner, rightBottomCorner);
            height = Vector2.Distance(leftBottomCorner, leftTopCorner);
        }

        public void AddOffset(Vector2 offset)
        {
            leftTopCorner += offset;
            rightTopCorner += offset;
            leftBottomCorner += offset;
            rightBottomCorner += offset;
        }

        public void DrawDebug()
        {
            var color = Color.cyan;
            Debug.DrawLine(leftTopCorner, rightTopCorner, color);
            Debug.DrawLine(rightTopCorner, rightBottomCorner, color);
            Debug.DrawLine(rightBottomCorner, leftBottomCorner, color);
            Debug.DrawLine(leftBottomCorner, leftTopCorner, color);
        }
    }
}