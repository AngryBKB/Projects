using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraHandler : MonoBehaviour
    {
        [SerializeField]
        private CameraType cameraType = CameraType.Scene;
        
        private Camera cachedCamera;
        private CameraEffectHandler cameraEffect;
        private CameraCaptureHandler cameraCapture;

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
            cameraEffect = GetComponent<CameraEffectHandler>();
            cameraCapture = GetComponent<CameraCaptureHandler>();
        }

        private void OnEnable()
        {
            CameraManager.Add(this);
        }

        private void OnDisable()
        {
            CameraManager.Remove(this);
        }

        public CameraType GetCameraType()
        {
            return cameraType;
        }

        public void SetCameraType(CameraType type)
        {
            if (cameraType == type)
            {
                return;
            }

            CameraManager.Remove(this);
            cameraType = type;
            CameraManager.Add(this);
        }

        public Camera GetCamera()
        {
            return cachedCamera;
        }

        public float GetDepth()
        {
            return cachedCamera.depth;
        }

        public void AddEffect(CameraEffect effect)
        {
            if (cameraEffect == null)
            {
                cameraEffect = gameObject.AddComponent<CameraEffectHandler>();
            }

            cameraEffect.AddEffect(effect);
        }

        public void RemoveEffect(CameraEffect effect)
        {
            if (cameraEffect == null)
            {
                return;
            }
            
            cameraEffect.RemoveEffect(effect);
        }

        public void Capture(CaptureOperation capture)
        {
            if (cameraCapture == null)
            {
                cameraCapture = gameObject.AddComponent<CameraCaptureHandler>();
            }
            
            cameraCapture.Capture(capture);
        }
    }
}