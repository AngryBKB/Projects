using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    public class CameraBrainBase : GameBehaviour
    {
        protected Transform cachedTransform;
        protected Camera cachedCamera;
        
        protected virtual void Awake()
        {
            cachedTransform = transform;
            cachedCamera = GetComponent<Camera>();
        }
        
        public bool ScreenPointToWorld(Vector3 screenPoint, RaycastHit[] hits, LayerMask layerMask, out Vector3 point, float maxDistance = 1000)
        {
            var ray = cachedCamera.ScreenPointToRay(screenPoint);
            var num = Physics.RaycastNonAlloc(ray, hits, maxDistance, layerMask.value);
            if (num > 0)
            {
                var hit = new RaycastHit();
                for (var i = 0; i < num; i++)
                {
                    if (hits[i].distance == 0)
                    {
                        continue;
                    }
                
                    if (hit.distance == 0 || hits[i].distance < hit.distance)
                    {
                        hit = hits[i];
                    }
                }
    
                point = hit.point;
                return true;
            }
            
            point = Vector3.zero;
            return false;
        }
        
        public Camera GetCamera()
        {
            return cachedCamera;
        }
    }
}