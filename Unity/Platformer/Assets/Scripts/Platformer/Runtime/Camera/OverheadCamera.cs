using UnityEngine;

namespace Platformer
{
    public class OverheadCamera : PlayerCamera
    {
        [SerializeField, Min(0)]
        private float moveSmoothTime = 0.2f;
        
        [SerializeField, Min(0)]
        private float zoomSensitivity = 15;

        private Vector3 moveDirection;
        private Vector3 dampVelocity;
        private Vector3 targetPosition;

        protected override void Start()
        {
            base.Start();
            targetPosition = cachedTransform.position;
        }

        public void Move(Direction6 direction, Space space = Space.World)
        {
            if (direction == 0)
            {
                return;
            }

            var move = Vector3.zero;
            bool isWorld = space == Space.World;
            if ((direction & Direction6.Up) != 0)
            {
                move += isWorld ? Vector3.up : cachedTransform.up;
            }
            
            if ((direction & Direction6.Down) != 0)
            {
                move += isWorld ? Vector3.down : -cachedTransform.up;
            }
            
            if ((direction & Direction6.Left) != 0)
            {
                move += isWorld ? Vector3.left : -cachedTransform.right;
            }
            
            if ((direction & Direction6.Right) != 0)
            {
                move += isWorld ? Vector3.right : cachedTransform.right;
            }

            if ((direction & Direction6.Forward) != 0)
            {
                move += isWorld ? Vector3.forward : cachedTransform.forward;
            }
            
            if ((direction & Direction6.Back) != 0)
            {
                move += isWorld ? Vector3.back : -cachedTransform.forward;
            }

            moveDirection += move;
        }

        public override void OnUpdate(float deltaTime)
        {
            base.OnUpdate(deltaTime);
            var position = cachedTransform.position;
            if (moveDirection != Vector3.zero)
            {
                position += Vector3.Normalize(moveDirection);
                moveDirection = Vector3.zero;
            }
            
            cachedTransform.position = Vector3.SmoothDamp(cachedTransform.position, position + moveDirection, ref dampVelocity, moveSmoothTime);
        }

        public override void SetPosition(Vector3 position)
        {
            base.SetPosition(position);
            targetPosition = position;
            dampVelocity = Vector3.zero;
        }

        public override void OnZoom(float value)
        {
            targetPosition += value * zoomSensitivity * cachedTransform.forward;
        }
    }
}
