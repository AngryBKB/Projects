using UnityEngine;

namespace Examples
{
    public class CameraTransformer : MonoBehaviour
    {
        private CameraHandler handler;
        private Transform cachedTransform;
        
        private void Awake()
        {
            cachedTransform = transform;

            if (CameraManager.hasInstance)
            {
                handler = CameraManager.Instance.main;
            }
        }

        private void LateUpdate()
        {
#if UNITY_EDITOR
            if (handler == null)
            {
                return;
            }
#endif

            var t = handler.transform;
            t.SetPositionAndRotation(cachedTransform.position, cachedTransform.rotation);
        }
    }
}