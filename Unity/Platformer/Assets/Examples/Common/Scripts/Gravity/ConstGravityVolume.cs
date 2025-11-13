using UnityEngine;

namespace Platformer.Example
{
    public class ConstGravityVolume : GravityVolume
    {
        [SerializeField]
        protected Vector3 direction = Vector3.down;
    
        public override Vector3 GetGravity(Vector3 position, Quaternion rotation)
        {
            return direction * strength;
        }
    
        public override Vector3 GetGravityDirection(Vector3 position, Quaternion rotation)
        {
            return direction;
        }
    }
}
