using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class PlayerCamera : GameCamera
    {
        [Header("Collision Settings")]
        [SerializeField, Range(0.00001f, 1)]
        protected float cameraRadius = 0.2f;

        [SerializeField]
        protected LayerMask collisionMask;
        
        [SerializeField]
        protected List<Collider> ignoreColliders = new List<Collider>();
        
        [Header("Follow Settings")]
        [SerializeField]
        protected Transform follow;
        
        [SerializeField]
        protected Vector3 offset;
        
        protected CameraTarget target;
        
        private static readonly RaycastHit[] raycastHits = new RaycastHit[8];

        public Vector3 CalcFollowPosition()
        {
            var position = follow.position;
            position += follow.rotation * offset;
            return position;
        }

        public virtual bool CollisionCast(Vector3 position, Vector3 direction, float distance, out float outDistance)
        {
            var isHit = false;
            outDistance = distance;
            if (collisionMask.value != 0)
            {
                var num = Physics.SphereCastNonAlloc(position, cameraRadius, direction, raycastHits, distance, collisionMask.value, QueryTriggerInteraction.Ignore);
                for (var i = 0; i < num; i++)
                {
                    var ignore = false;
                    var hit = raycastHits[i];
                    for (var j = 0; j < ignoreColliders.Count; j++)
                    {
                        if (ignoreColliders[j] == hit.collider)
                        {
                            ignore = true;
                            break;
                        }
                    }

                    if (!ignore)
                    {
                        ignore = hit.collider.TryGetComponent<IFadable>(out _);
                    }

                    if (ignore)
                    {
                        continue;
                    }

                    var hitDistance = hit.distance;
                    if (hitDistance > 0 && hitDistance <= outDistance)
                    {
                        outDistance = hitDistance;
                        isHit = true;
                    }
                }      
            }

            return isHit;
        }

        public int CollisionOverlap(Vector3 position, Vector3 direction, float distance, out RaycastHit[] hits)
        {
            var num = Physics.SphereCastNonAlloc(position, cameraRadius, direction, raycastHits, distance, -1, QueryTriggerInteraction.Ignore);
            hits = raycastHits;
            return num;
        }

        protected void ObjectFading(Vector3 position, Vector3 direction, float distance)
        {
            position += direction * (nearClipPlane + cameraRadius / 2);
            var num = CollisionOverlap(position, direction, distance - nearClipPlane - cameraRadius, out var hits);
            for (var i = 0; i < num; i++)
            {
                if (ignoreColliders.Contains(hits[i].collider))
                {
                    continue;
                }

                var fadable = hits[i].collider.GetComponent<IFadable>();
                fadable?.FadeIn();
            }
        }
        
        public void AddIgnoreCollider(Collider c)
        {
            for (var i = 0; i < ignoreColliders.Count; i++)
            {
                if (ignoreColliders[i] == c)
                {
                    return;
                }
            }

            ignoreColliders.Add(c);
        }
        
        public void AddIgnoreColliders(Collider[] cs)
        {
            if (cs == null || cs.Length == 0)
            {
                return;
            }

            for (var i = 0; i < cs.Length; i++)
            {
                var c = cs[i];
                var exist = false;
                for (var j = 0; j < ignoreColliders.Count; j++)
                {
                    if (ignoreColliders[j] == c)
                    {
                        exist = true;
                        break;
                    }
                }

                if (exist)
                {
                    continue;
                }
                
                ignoreColliders.Add(c);
            }
        }

        public void RemoveIgnoreCollider(Collider c)
        {
            ignoreColliders.Remove(c);
        }
        
        public void RemoveIgnoreColliders(Collider[] cs)
        {
            if (cs == null || cs.Length == 0)
            {
                return;
            }
            
            for (var i = 0; i < cs.Length; i++)
            {
                var c = cs[i];
                ignoreColliders.Remove(c);
            }
        }

        public void ClearIgnoreColliders()
        {
            ignoreColliders.Clear();
        }

        public Transform GetFollow()
        {
            return follow;
        }

        public void SetFollow(Transform value)
        {
            follow = value;
        }

        public float GetCameraRadius()
        {
            return cameraRadius;
        }
        
        public void SetCameraRadius(float value)
        {
            cameraRadius = Mathf.Clamp(value, 0.00001f, 1);
        }

        public LayerMask GetCollisionMask()
        {
            return collisionMask;
        }
        
        public void SetCollisionMask(LayerMask value)
        {
            collisionMask = value;
        }

        public Vector3 GetOffset()
        {
            return offset;
        }
        
        public void SetOffset(Vector3 value)
        {
            offset = value;
        }
    }
}