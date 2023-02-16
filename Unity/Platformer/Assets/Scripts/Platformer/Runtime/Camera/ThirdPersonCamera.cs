using UnityEngine;

namespace Platformer
{
    public class ThirdPersonCamera : PlayerCamera
    {
        [SerializeField, Min(0)]
        private float distance = 8;

        [SerializeField, Min(0)]
        private float distanceMoveSpeed = 10;

        [SerializeField, Min(0)]
        private float minDistance;

        [SerializeField, Min(0)]
        private float maxDistance = 20;

        private float currentDistance;

        protected override void Start()
        {
            base.Start();
            currentDistance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            minDistance = Mathf.Min(minDistance, maxDistance);
            maxDistance = Mathf.Max(minDistance, maxDistance);
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
#endif

        protected override void Update()
        {
            base.Update();

            if (isActivate && !IsBlending())
            {
                var rotation = playerController.GetRotationInput();
                var followPosition = CalcFollowPosition();
                var direction = rotation * Vector3.back;
                CalcDistance(followPosition, direction);
                var position = followPosition + direction * currentDistance;
                cachedTransform.SetPositionAndRotation(position, rotation);
            }
        }

        private void CalcDistance(Vector3 position, Vector3 direction)
        {
            if (collisionMask.value == 0)
            {
                currentDistance = Mathf.Clamp(distance, minDistance, maxDistance);
            }
            else
            {
                var isHit = CollisionCast(position, direction, distance, out var targetDistance);
                if (isHit && targetDistance <= currentDistance)
                {
                    currentDistance = targetDistance;
                }
                else
                {
                    currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * distanceMoveSpeed);
                }
                
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
            }
        }
        
        public override Vector3 ProcessInputValue(Vector2 inputValue)
        {
            var rotation = playerController.GetRotationInput();
            return rotation * Vector3.forward * inputValue.y + rotation * Vector3.right * inputValue.x;
        }
    }
}
