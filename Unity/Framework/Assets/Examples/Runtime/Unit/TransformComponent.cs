using System;
using Framework.EntityComponent;

namespace Examples
{
    public class TransformComponent : ComponentBase
    {
        public LVector3 position = LVector3.zero;
        public LVector3 direction = LVector3.forward;

        public event Action onPositionChange;
        public event Action onPositionTeleport;
        public event Action onRotationChange;
        public event Action onRotationTeleport;

        public void MovePosition(LVector3 newPosition)
        {
            SetPositionInternal(newPosition);
        }

        public void TeleportPosition(LVector3 newPosition)
        {
            SetPositionInternal(newPosition);
            if (onPositionTeleport != null)
            {
                onPositionTeleport();
            }
        }

        private void SetPositionInternal(LVector3 newPosition)
        {
            position = newPosition;
            if (onPositionChange != null)
            {
                onPositionChange();
            }
        }

        public void MoveDirection(LVector3 newDirection)
        {
            SetDirectionInternal(newDirection);
        }

        public void TeleportDirection(LVector3 newDirection)
        {
            SetDirectionInternal(newDirection);
            if (onRotationTeleport != null)
            {
                onRotationTeleport();
            }
        }

        private void SetDirectionInternal(LVector3 newDirection)
        {
            direction = newDirection;
            if (onRotationChange != null)
            {
                onRotationChange();
            }
        }
    }
}