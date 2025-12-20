using UnityEngine;

namespace Examples
{
    public class CameraTransformer : MonoBehaviour
    {
        private CameraHandler handler;
        private Transform cachedTransform;
        
        private void Awake()
        {
            if (CameraManager.hasInstance)
            {
                handler = CameraManager.Instance.main;
                cachedTransform = transform;
            }
            else
            {
                enabled = false;
                if (gameObject.TryGetComponent(out AudioListener audioListener))
                {
                    audioListener.enabled = false;
                }
            }
        }

        private void LateUpdate()
        {
            var t = handler.transform;
            t.SetPositionAndRotation(cachedTransform.position, cachedTransform.rotation);
        }
    }
}