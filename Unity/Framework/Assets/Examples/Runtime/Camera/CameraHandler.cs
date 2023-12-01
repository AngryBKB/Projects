using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraHandler : MonoBehaviour
    {
        [SerializeField]
        private CameraType cameraType = CameraType.Scene;
        
        private Camera cachedCamera;
        private CameraEffectHandler camereEffect;
        private CameraCaptureHandler cameraCapture;

        private void Awake()
        {
            cachedCamera = GetComponent<Camera>();
            camereEffect = GetComponent<CameraEffectHandler>();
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

        public void AddEffect(CameraEffect effect)
        {
            if (camereEffect == null)
            {
                camereEffect = gameObject.AddComponent<CameraEffectHandler>();
            }

            camereEffect.AddEffect(effect);
        }

        public void RemoveEffect(CameraEffect effect)
        {
            if (camereEffect == null)
            {
                return;
            }
            
            camereEffect.RemoveEffect(effect);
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