using UnityEngine;

namespace Platformer.Example
{
    public class Teleporter : Volume
    {
        [SerializeField]
        private Transform teleportTo;
    
        [SerializeField]
        private bool teleportRotation;
        
        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            if (teleportTo == null)
            {
                return;
            }
            
            if (other.TryGetComponent(out Actor actor))
            {
                if (teleportRotation)
                {
                    actor.SetPositionAndRotation(teleportTo.position, teleportTo.rotation);
                }
                else
                {
                    actor.SetPosition(teleportTo.position);
                }
            }
            else
            {
                var attachedRigidbody = other.attachedRigidbody;
                if (attachedRigidbody != null)
                {
                    attachedRigidbody.position = teleportTo.position;
    
                    if (teleportRotation)
                    {
                        attachedRigidbody.rotation = teleportTo.rotation;
                    }
                }
    
                if (teleportRotation)
                {
                    other.transform.SetPositionAndRotation(teleportTo.position, teleportTo.rotation);
                }
                else
                {
                    other.transform.position = teleportTo.position;
                }
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (teleportTo == null)
            {
                return;
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, teleportTo.position);
        }
#endif
    }
}
