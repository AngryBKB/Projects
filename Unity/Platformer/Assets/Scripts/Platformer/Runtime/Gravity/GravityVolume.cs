using UnityEngine;

namespace Platformer
{
    public abstract class GravityVolume : Volume
    {
        [SerializeField]
        protected float strength = 9.81f;
    
        public virtual Vector3 GetGravity(Vector3 position)
        {
            return Vector3.zero;
        }
    
        public virtual float GetGravityStrength(Vector3 position)
        {
            return strength;
        }
    
        public virtual Vector3 GetGravityDirection(Vector3 position)
        {
            return Vector3.zero;
        }
    
        protected override void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out Gravity gravity))
            {
                gravity.RegisterGravityVolume(this);
            }
        }
    
        protected override void OnTriggerExit(Collider other)
        {
            if (other.TryGetComponent(out Gravity gravity))
            {
                gravity.UnregisterGravityVolume(this);
            }
        }
    }
}
