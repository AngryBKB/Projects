using UnityEngine;

public class Teleporter : MonoBehaviour
{
    [SerializeField]
    private Transform teleportTo;
    
    private void OnTriggerEnter(Collider other)
    {
        if (teleportTo == null)
        {
            return;
        }

        var attachedRigidbody = other.attachedRigidbody;
        if (attachedRigidbody != null)
        {
            attachedRigidbody.position = teleportTo.position;
            //attachedRigidbody.rotation = teleportTo.rotation;
        }
    
        //var otherTransform = other.transform;
        //otherTransform.position = teleportTo.position;
        //otherTransform.rotation = teleportTo.rotation;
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