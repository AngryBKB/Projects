// using UnityEngine;
//
// public class ThirdPersonCamera : PlayerCamera
// {
//     [SerializeField]
//     private Transform target;
//
//     [SerializeField, Min(0)]
//     private float distanceToTarget = 8;
//
//     [SerializeField, Min(0)]
//     private float focusRadius = 1;
//
//     [SerializeField, Range(0, 1)]
//     private float focusCentering = 0.75f;
//
//     [SerializeField]
//     private LayerMask collisionMask;
//
//     private Transform cachedTransform;
//     private Vector3 focusPoint;
//     private float currentDistanceToTarget;
//     private float followScale = 1;
//     private RaycastHit[] raycastHits;
//
//     protected override void Awake()
//     {
//         base.Awake();
//         cachedTransform = transform;
//         raycastHits = new RaycastHit[4];
//     }
//
//     private void LateUpdate()
//     {
//         UpdateRotation();
//         UpdateFocusPosition();
//         UpdateDistanceToTarget();
//         cachedTransform.position = focusPoint - cachedTransform.rotation * Vector3.forward * currentDistanceToTarget;
//     }
//
//     private void UpdateFocusPosition()
//     {
//         var targetPoint = target.position;
//         var radius = focusRadius * followScale;
//         if (radius > 0)
//         {
//             var distance = Vector3.Distance(focusPoint, targetPoint);
//             if (distance > radius)
//             {
//                 focusPoint = Vector3.Lerp(targetPoint, focusPoint, radius / distance);
//             }
//             else if (distance > 0.001f)
//             {
//                 var lerp = Mathf.Pow(1 - focusCentering, Time.unscaledDeltaTime);
//                 focusPoint = Vector3.Lerp(targetPoint, focusPoint, lerp);
//             }
//         }
//         else
//         {
//             focusPoint = targetPoint;
//         }
//     }
//
//     private void UpdateRotation()
//     {
//         cachedTransform.rotation = playerController.GetRotationInput();
//     }
//
//     private void UpdateDistanceToTarget()
//     {
//         var distance = distanceToTarget * followScale;
//         var num = Physics.RaycastNonAlloc(focusPoint, cachedTransform.rotation * Vector3.back, raycastHits, distance, collisionMask.value);
//         for (var i = 0; i < num; i++)
//         {
//             var hitDistance = raycastHits[i].distance - 0.15f;
//             if (hitDistance < distance)
//             {
//                 distance = hitDistance;
//             }
//         }
//
//         currentDistanceToTarget = distance;
//     }
//
//     public void SetTarget(Transform newTarget)
//     {
//         target = newTarget;
//     }
//
//     public Vector3 GetForward()
//     {
//         return cachedTransform.forward;
//     }
//
//     public Vector3 GetForward(Vector3 up)
//     {
//         return Vector3.ProjectOnPlane(cachedTransform.forward, up).normalized;
//     }
//
//     public Vector3 GetRight()
//     {
//         return cachedTransform.right;
//     }
//     
//     public Vector3 GetRight(Vector3 up)
//     {
//         return Vector3.ProjectOnPlane(cachedTransform.right, up).normalized;
//     }
//
//     public void SetFollowScale(float scale)
//     {
//         followScale = scale;
//     }
//
// #if UNITY_EDITOR
//     private void OnDrawGizmosSelected()
//     {
//         Gizmos.color = Color.red;
//         Gizmos.DrawWireSphere(focusPoint, 0.25f);
//     }
// #endif
// }