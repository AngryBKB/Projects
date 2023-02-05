using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(Collider))]
    public class PhysicsVolume : Volume
    {
        [SerializeField]
        private int priority;
    
        [SerializeField]
        private float friction;

        [SerializeField]
        private float maxFallSpeed = 100;
    
        [SerializeField]
        private bool waterVolume;
    
        private Collider cachedCollider;
        
        protected override void OnTriggerEnter(Collider other)
        {
            var actor = other.GetComponent<Actor>();
            if (actor)
            {
                actor.EnterPhysicsVolume(this);
            }
        }
    
        protected override void OnTriggerExit(Collider other)
        {
            var actor = other.GetComponent<Actor>();
            if (actor != null)
            {
                actor.ExitPhysicsVolume(this);
            }
        }
    
        public int GetPriority()
        {
            return priority;
        }
    
        public float GetFriction()
        {
            return friction;
        }

        public float GetMaxFallSpeed()
        {
            return maxFallSpeed;
        }
    
        public bool GetWaterVolume()
        {
            return waterVolume;
        }
    
        public Collider GetCollider()
        {
            if (cachedCollider == null)
            {
                cachedCollider = GetComponent<Collider>();
            }
            
            return cachedCollider;
        }
    }
}
