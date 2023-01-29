using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Volume : MonoBehaviour
{
    protected virtual void OnTriggerEnter(Collider other)
    {
        
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        
    }
}
