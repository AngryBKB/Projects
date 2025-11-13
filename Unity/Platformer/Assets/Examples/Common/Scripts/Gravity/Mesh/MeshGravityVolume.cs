using UnityEngine;

namespace Platformer.Example
{
    public class MeshGravityVolume : GravityVolume
    {
        private Transform cachedTransform;
        private Collider cachedCollider;

        protected override void Start()
        {
            base.Start();
            cachedTransform = transform;
            cachedCollider = GetComponent<Collider>();
        }

        public override Vector3 GetGravity(Vector3 position, Quaternion rotation)
        {
            return GetGravityDirection(position, rotation) * strength;
        }

        public override Vector3 GetGravityDirection(Vector3 position, Quaternion rotation)
        {
            var direction = rotation * Vector3.down;
            var ray = new Ray
            {
                origin = position - direction,
                direction = direction
            };

            if (cachedCollider.Raycast(ray, out var hit, 100))
            {
                return -hit.normal;
            }

            direction = cachedTransform.position - position;
            return Vector3.Normalize(direction);
        }
    }
}