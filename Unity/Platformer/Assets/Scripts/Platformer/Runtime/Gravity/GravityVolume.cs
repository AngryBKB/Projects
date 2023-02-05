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
            var gravity = other.GetComponent<Gravity>();
            if (gravity != null)
            {
                gravity.RegisterGravityVolume(this);
            }
        }
    
        protected override void OnTriggerExit(Collider other)
        {
            var gravity = other.GetComponent<Gravity>();
            if (gravity != null)
            {
                gravity.UnregisterGravityVolume(this);
            }
        }
    }
}
