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

        [Header("Control Settings")]
        [SerializeField]
        private Vector3 forward = Vector3.forward;
        
        [SerializeField]
        private bool canRotate = true;
        
        [SerializeField]
        private ControlSettings controlSettings;
        
        private float currentDistance;
        private float distanceSmoothVelocity;

        protected override void Start()
        {
            base.Start();
            currentDistance = Mathf.Clamp(distance, minDistance, maxDistance);
            controlSettings.rotatorDamp.Set(cachedTransform.rotation);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            minDistance = Mathf.Min(minDistance, maxDistance);
            maxDistance = Mathf.Max(minDistance, maxDistance);
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        private void Reset()
        {
            controlSettings.rotatorDamp.pitch.time = 0.2f;
            controlSettings.rotatorDamp.yaw.time = 0.2f;
            controlSettings.rotatorDamp.roll.time = 0.2f;
            controlSettings.minPitchAngle = -30;
            controlSettings.maxPitchAngle = 85;
        }
#endif

        public override void OnUpdate(float deltaTime)
        {
            base.OnUpdate(deltaTime);
            controlSettings.rotatorDamp.Smooth();
            CalcForward();
            var rotation = GetRotation();
            var followPosition = CalcFollowPosition();
            var direction = Vector3.Normalize(rotation * Vector3.back);
            CalcDistance(followPosition, direction);
            var position = followPosition + direction * currentDistance;
            cachedTransform.SetPositionAndRotation(position, rotation);

            ObjectFading(position, -direction, currentDistance);
        }

        private void CalcForward()
        {
            forward = Vector3.Normalize(Vector3.ProjectOnPlane(forward, follow.up));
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
        
        public override Quaternion GetRotation()
        {
            return Quaternion.LookRotation(forward, follow.up) * controlSettings.rotatorDamp.Quaternion();
        }
        
        public override void SetRotation(Quaternion value)
        {
            controlSettings.rotatorDamp.Set(value);
        }

        public override void OnBlendIn(ICamera outCamera)
        {
            base.OnBlendIn(outCamera);
            if (outCamera != null)
            {
                controlSettings.rotatorDamp.Set(outCamera.GetRotation());
                controlSettings.rotatorDamp.Sync();
            }
        }

        public override void AddPitch(float value)
        {
            if (!canRotate)
            {
                return;
            }
            
            if (controlSettings.inversePitchInput)
            {
                value *= -1;
            }
            
            var pitch = controlSettings.rotatorDamp.pitch.target;
            value = Mathf.Clamp(value, controlSettings.minPitchAngle - pitch, controlSettings.maxPitchAngle - pitch);
            controlSettings.rotatorDamp.AddPitch(value);
        }

        public override void AddYaw(float value)
        {
            if (!canRotate)
            {
                return;
            }
            
            if (controlSettings.inverseYawInput)
            {
                value *= -1;
            }
            
            controlSettings.rotatorDamp.AddYaw(value);
        }

        public override void AddRoll(float value)
        {
            if (!canRotate)
            {
                return;
            }
            
            controlSettings.rotatorDamp.AddRoll(value);
        }

        public Vector3 GetForward()
        {
            return Vector3.forward;
        }

        public void SetForward(Vector3 value)
        {
            forward = value;
        }

        public bool GetCanRotate()
        {
            return canRotate;
        }

        public void SetCanRotate(bool value)
        {
            canRotate = value;
        }
    }
}
