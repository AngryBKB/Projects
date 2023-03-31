using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(Rigidbody))]
    public class KinematicSimulator : PhysicsSimulator
    {
        protected Rigidbody cachedRigidbody;
        
        public override int priority
        {
            get
            {
                return 100;
            }
        }
    
        protected virtual void Awake()
        {
            cachedRigidbody = GetComponent<Rigidbody>();
            cachedRigidbody.useGravity = false;
            cachedRigidbody.isKinematic = true;
            cachedRigidbody.drag = 0;
            cachedRigidbody.angularDrag = 0;
        }
    
        protected virtual void Start()
        {
            
        }
    
        public Vector3 GetPosition()
        {
            return cachedRigidbody.position;
        }
    }
}
