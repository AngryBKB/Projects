using Cinemachine;
using UnityEngine;

namespace Platformer.Example.MinimalCinemachine
{
    [RequireComponent(typeof(CinemachineVirtualCamera))]
    public class CinemachineCamera : CameraBase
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
        
        [SerializeField]
        protected CameraTarget cameraTarget;

        private float currentDistance;
        private float distanceSmoothVelocity;
        
        private CinemachineVirtualCamera virtualCamera;
        private Cinemachine3rdPersonFollow personFollow;

        protected override void Awake()
        {
            base.Awake();
            virtualCamera = GetComponent<CinemachineVirtualCamera>();
            personFollow = virtualCamera.AddCinemachineComponent<Cinemachine3rdPersonFollow>();
            currentDistance = Mathf.Clamp(distance, minDistance, maxDistance);

            personFollow.CameraCollisionFilter = LayerMask.GetMask("Platform");
            personFollow.CameraRadius = 0.2f;
        }

        private void LateUpdate()
        {
            currentDistance = Mathf.SmoothDamp(currentDistance, distance, ref distanceSmoothVelocity, distanceSmoothTime);
            personFollow.CameraDistance = currentDistance;
        }

        public override void SetPriority(int value)
        {
            virtualCamera.Priority = value;
        }

        public override int GetPriority()
        {
            return virtualCamera.Priority;
        }

        public override void SetCameraTarget(CameraTarget value)
        {
            cameraTarget = value;
            cameraTarget.SetCanOrbit(true);
            cameraTarget.SetDeadZone(Vector3.zero);
            cameraTarget.SetSoftZone(Vector3.zero);
            var t = cameraTarget.transform;
            virtualCamera.Follow = t;
            virtualCamera.LookAt = t;
        }
        
        public override void OnZoom(float value)
        {
            distance -= value * zoomSensitivity;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
    }
}