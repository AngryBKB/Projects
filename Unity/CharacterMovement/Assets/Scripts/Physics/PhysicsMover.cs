// using UnityEngine;
//
// [RequireComponent(typeof(Rigidbody))]
// public class PhysicsMover : PhysicsSimulator
// {
//     protected Rigidbody cachedRigidbody;
//     
//     public override int priority
//     {
//         get
//         {
//             return 100;
//         }
//     }
//
//     protected virtual void Awake()
//     {
//         cachedRigidbody = GetComponent<Rigidbody>();
//         cachedRigidbody.useGravity = false;
//         cachedRigidbody.isKinematic = true;
//         cachedRigidbody.drag = 0;
//         cachedRigidbody.angularDrag = 0;
//     }
//
//     protected virtual void Start()
//     {
//
//     }
//
//     public virtual Vector3 velocity { get; protected set; }
//     public virtual Vector3 angularVelocity { get; protected set; }
//     
//     protected void UpdateVelocity(Vector3 deltaPosition)
//     {
//         velocity = deltaPosition / deltaTime;
//     }
//     
//     protected void UpdateAngularVelocity(Vector3 deltaRotation)
//     {
//         angularVelocity = deltaRotation * (Mathf.Deg2Rad / deltaTime);
//     }
//
//     protected void UpdateVelocity(Vector3 deltaPosition, Vector3 deltaRotation)
//     {
//         velocity = deltaPosition / deltaTime;
//         angularVelocity = deltaRotation * (Mathf.Deg2Rad / deltaTime);
//     }
// }