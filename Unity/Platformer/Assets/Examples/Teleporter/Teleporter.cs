using UnityEngine;

namespace Platformer.Example
{
    public class Teleporter : MonoBehaviour
    {
        [SerializeField]
        private Transform teleportTo;
    
        [SerializeField]
        private bool teleportRotation;
        
        private void OnTriggerEnter(Collider other)
        {
            if (teleportTo == null)
            {
                return;
            }
            
            if (other.TryGetComponent(out CharacterMovement movement))
            {
                if (teleportRotation)
                {
                    movement.SetPositionAndRotation(teleportTo.position, teleportTo.rotation, true);
                }
                else
                {
                    movement.SetPosition(teleportTo.position, true);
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
            
            Debug.DrawLine(transform.position, teleportTo.position, Color.yellow);
        }
    #endif
    }
}
