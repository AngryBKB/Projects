using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class ThirdPersonCamera : PlayerCamera2
    {
        [SerializeField, Range(0.00001f, 1)]
        private float cameraRaidus = 0.2f;
        
        [SerializeField, Min(0)]
        private float distance = 8;

        [SerializeField, Min(0)]
        private float distanceMoveSpeed = 10;

        [SerializeField, Min(0)]
        private float minDistance;

        [SerializeField, Min(0)]
        private float maxDistance = 20;

        [SerializeField]
        private LayerMask collisionMask;

        [SerializeField]
        private List<Collider> ignoreColliders = new List<Collider>();

        private static readonly RaycastHit[] raycastHits = new RaycastHit[8];

        private float currentDistance;

        protected override void Start()
        {
            base.Start();
            currentDistance = Mathf.Clamp(distance, minDistance, maxDistance);
        }

        protected override void Update()
        {
            base.Update();

            if (!IsBlending())
            {
                var rotation = playerController.GetRotationInput();
                CalcDistance(rotation);
                var followPosition = CalcFollowPosition();
                var position = followPosition - rotation * Vector3.forward * currentDistance;
                cachedTransform.SetPositionAndRotation(position, rotation);
            }
        }

        private void CalcDistance(Quaternion rotation)
        {
            if (collisionMask.value == 0)
            {
                currentDistance = Mathf.Clamp(distance, minDistance, maxDistance);
            }
            else
            {
                var targetDistance = distance;
                var num = Physics.SphereCastNonAlloc(follow.position, cameraRaidus, rotation * Vector3.back, raycastHits, targetDistance, collisionMask.value, QueryTriggerInteraction.Ignore);
                var obstruction = false;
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
                    if (hitDistance > 0 && hitDistance < targetDistance)
                    {
                        targetDistance = hitDistance;
                        obstruction = true;
                    }
                }

                if (obstruction && targetDistance < currentDistance)
                {
                    currentDistance = targetDistance;
                }
                else
                {
                    currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * distanceMoveSpeed);
                }
                
                currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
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
    }
}
