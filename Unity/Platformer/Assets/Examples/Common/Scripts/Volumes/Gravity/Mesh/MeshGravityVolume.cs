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

        public override Vector3 GetGravity(Vector3 position)
        {
            return GetGravityDirection(position) * strength;
        }

        public override Vector3 GetGravityDirection(Vector3 position)
        {
            var path = cachedTransform.position - position;
            var direction = Vector3.Normalize(path);

            var ray = new Ray
            {
                origin = position - direction,
                direction = direction
            };

            Debug.DrawRay(ray.origin, ray.direction * (Vector3.Magnitude(path) + 1));
            if (cachedCollider.Raycast(ray, out var hit, Vector3.Magnitude(path) + 1))
            {
                Debug.DrawRay(hit.point, hit.normal, Color.red);
                return -hit.normal;
            }

            return Vector3.zero;
        }
    }
}