using UnityEngine;

namespace Platformer.Example
{
    public class Planet : KinematicSimulator
    {
        [SerializeField]
        private Vector3 orbitAxis = Vector3.forward;
        
        [SerializeField]
        private float orbitSpeed = 2;
    
        public override int priority
        {
            get
            {
                return 200;
            }
        }

        public override void Simulate(float deltaTime)
        {
            var deltaRotation = Vector3.Normalize(orbitAxis) * (deltaTime * orbitSpeed);
            cachedRigidbody.rotation *= Quaternion.Euler(deltaRotation);
        }
    }
}
