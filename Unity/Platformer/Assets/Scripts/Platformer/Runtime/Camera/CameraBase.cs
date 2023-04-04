using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public abstract class CameraBase : MonoBehaviour
    {
        protected Transform cachedTransform;

        protected virtual void Awake()
        {
            cachedTransform = transform;
        }
        
        public virtual void OnZoom(float value)
        {
            
        }

        public virtual void SetCameraTarget(CameraTarget value)
        {
            
        }
        
        public virtual bool ScreenPointToWorld(Vector3 screenPoint, RaycastHit[] hits, LayerMask layerMask, out Vector3 point, float maxDistance = 1000)
        {
            point = Vector3.zero;
            return false;
        }

        public virtual void SetPriority(int value)
        {
            
        }
        
        public virtual int GetPriority()
        {
            return 0;
        }

        public virtual Vector3 GetPosition()
        {
            return cachedTransform.position;
        }

        public virtual void SetPosition(Vector3 position)
        {
            cachedTransform.position = position;
        }

        public virtual Quaternion GetRotation()
        {
            return cachedTransform.rotation;
        }

        public virtual void SetRotation(Quaternion rotation)
        {
            cachedTransform.rotation = rotation;
        }
    }
}