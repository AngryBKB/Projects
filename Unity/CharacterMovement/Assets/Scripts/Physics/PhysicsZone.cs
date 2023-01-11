using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PhysicsZone : MonoBehaviour
{
    protected virtual void OnTriggerEnter(Collider other)
    {
        
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        
    }
}