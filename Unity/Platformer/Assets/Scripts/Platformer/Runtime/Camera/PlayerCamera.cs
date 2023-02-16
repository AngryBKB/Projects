using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class PlayerCamera : GameCamera
    {
        [Header("Collision Settings")]
        [SerializeField, Range(0.00001f, 1)]
        protected float cameraRaidus = 0.2f;

        [SerializeField]
        protected LayerMask collisionMask;
        
        [SerializeField]
        protected List<Collider> ignoreColliders = new List<Collider>();
        
        [Header("Follow Settings")]
        [SerializeField]
        protected Vector3 offset;
        
        protected PlayerController playerController;
        protected Transform follow;
        
        private static readonly RaycastHit[] raycastHits = new RaycastHit[8];

        public Vector3 CalcFollowPosition()
        {
            var position = follow.position;
            position += follow.rotation * offset;
            return position;
        }

        public virtual bool CollisionCast(Vector3 position, Vector3 direction, float distance, out float outDistance)
        {
            var obstruction = false;
            outDistance = distance;
            if (collisionMask.value != 0)
            {
                var num = Physics.SphereCastNonAlloc(position, cameraRaidus, direction, raycastHits, distance, collisionMask.value, QueryTriggerInteraction.Ignore);
                for (var i = 0; i < num; i++)
                {
                    var ignore = false;
                    for (var j = 0; j < ignoreColliders.Count; j++)
                    {
                        if (ignoreColliders[j] == raycastHits[i].collider)
                        {
                            ignore = true;
                            break;
                        }
                    }

                    if (ignore)
                    {
                        continue;
                    }

                    var hitDistance = raycastHits[i].distance;
                    if (hitDistance > 0 && hitDistance <= outDistance)
                    {
                        outDistance = hitDistance;
                        obstruction = true;
                    }
                }      
            }

            return obstruction;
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

        public override PlayerController GetPlayerController()
        {
            return playerController;
        }
        
        public override void SetPlayerController(PlayerController value)
        {
            playerController = value;
        }

        public Transform GetTarget()
        {
            return follow;
        }

        public void SetFollow(Transform value)
        {
            follow = value;
        }

        public float GetCameraRaidus()
        {
            return cameraRaidus;
        }
        
        public void SetCameraRaidus(float value)
        {
            cameraRaidus = Mathf.Clamp(value, 0.00001f, 1);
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