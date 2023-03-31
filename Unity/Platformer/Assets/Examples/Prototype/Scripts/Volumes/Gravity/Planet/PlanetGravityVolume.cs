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
    
        public override Vector3 GetGravity(Vector3 position)
        {
            return GetGravityDirection(position) * strength;
        }
    
        public override Vector3 GetGravityDirection(Vector3 position)
        {
            return (planet.GetPosition() - position).normalized;
        }
    }
}
