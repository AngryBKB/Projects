using Cinemachine;
using UnityEngine;

namespace Platformer.Gameplay
{
    public class PlayerCamera : MonoBehaviour
    {
        private CinemachineVirtualCamera virtualCamera;
        
        private void Awake()
        {
            virtualCamera = GetComponentInChildren<CinemachineVirtualCamera>();
        }

        public void FollowTarget(Transform target)
        {
            virtualCamera.Follow = target;
        }

        public void SetCameraConfiner2D(Collider2D collider2D)
        {
            var confiner2D = GetComponentInChildren<CinemachineConfiner2D>();
            if (confiner2D)
            {
                confiner2D.m_BoundingShape2D = collider2D;
            }
        }
    }
}