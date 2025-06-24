using UnityEngine;

namespace Examples
{
    public class CameraTransformer : MonoBehaviour
    {
        private CameraHandler handler;
        private Transform cachedTransform;
        
        private void Awake()
        {
            handler = CameraManager.Instance.main;
            cachedTransform = transform;

#if UNITY_EDITOR
            if (handler == null)
            {
                enabled = false;
            }
#endif
        }

        private void LateUpdate()
        {
            var t = handler.transform;
            t.SetPositionAndRotation(cachedTransform.position, cachedTransform.rotation);
        }
    }
}