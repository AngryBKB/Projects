using UnityEngine;

namespace Platformer
{
    public class ThirdPersonCamera : PlayerCamera
    {
        [SerializeField, Min(0)]
        private float distance = 8;

        [SerializeField, Min(0)]
        private float distanceSmoothTime = 0.5f;

        [SerializeField, Min(0)]
        private float minDistance;

        [SerializeField, Min(0)]
        private float maxDistance = 20;
        
        [SerializeField, Min(0)]
        private float zoomSensitivity = 15;

        private float currentDistance;
        private float distanceSmoothVelocity;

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

        public override void OnUpdate(float deltaTime)
        {
            base.OnUpdate(deltaTime);
            
            var rotation = cameraTarget.GetRotation();
            var followPosition = cameraTarget.GetPosition();
            
            var direction = Vector3.Normalize(rotation * Vector3.back);
            CalcDistance(followPosition, direction);
            
            var position = followPosition + direction * currentDistance;
            cachedTransform.SetPositionAndRotation(position, rotation);

            ObjectFading(position, -direction, currentDistance);
        }
        
        private void CalcDistance(Vector3 position, Vector3 direction)
        {
            var isHit = CollisionCast(position, direction, distance, out var targetDistance);
            if (isHit && targetDistance <= currentDistance)
            {
                currentDistance = targetDistance;
            }
            else
            {
                currentDistance = Mathf.SmoothDamp(currentDistance, targetDistance, ref distanceSmoothVelocity, distanceSmoothTime);
            }
                
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }

        public override void OnZoom(float value)
        {
            distance -= value * zoomSensitivity;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        public override void OnBlendIn(CameraBrain cameraBrain, ICamera outCamera)
        {
            base.OnBlendIn(cameraBrain, outCamera);
            if (outCamera != null)
            {
                cameraTarget.SetRotation(outCamera.GetRotation());
            }
        }
    }
}
