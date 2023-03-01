using UnityEngine;

namespace Platformer.Example
{
    public class Planet : KinematicSimulator
    {
        [SerializeField]
        private Vector3 orbitAxis = Vector3.forward;
        
        [SerializeField]
        private float orbitSpeed = 2;
    
        private CharacterMovement movement;
    
        public override int priority
        {
            get
            {
                return 200;
            }
        }
    
    
        public override void Simulate(float deltaTime)
        {
            var deltaRotation = orbitAxis.normalized * (deltaTime * orbitSpeed);
            cachedRigidbody.rotation *= Quaternion.Euler(deltaRotation);
        }
    
        public Vector3 GetPosition()
        {
            return cachedRigidbody.position;
        }
    }
}
