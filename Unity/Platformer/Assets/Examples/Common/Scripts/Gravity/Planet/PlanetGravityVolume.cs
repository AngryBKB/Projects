using UnityEngine;

namespace Platformer.Example
{
    public class PlanetGravityVolume : GravityVolume
    {
        private Planet planet;
    
        protected override void Start()
        {
            base.Start();
            planet = GetComponent<Planet>();
        }
    
        public override Vector3 GetGravity(Vector3 position, Quaternion rotation)
        {
            return GetGravityDirection(position, rotation) * strength;
        }
    
        public override Vector3 GetGravityDirection(Vector3 position, Quaternion rotation)
        {
            return (planet.GetPosition() - position).normalized;
        }
    }
}
