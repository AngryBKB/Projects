using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public class CameraBase : MonoBehaviour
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