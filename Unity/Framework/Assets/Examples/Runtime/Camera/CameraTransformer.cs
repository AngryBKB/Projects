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
        }

        private void LateUpdate()
        {
            var t = handler.transform;
            t.position = cachedTransform.position;
            t.rotation = cachedTransform.rotation;
        }
    }
}