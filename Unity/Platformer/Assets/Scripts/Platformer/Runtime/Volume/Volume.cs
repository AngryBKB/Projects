using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(Collider))]
    public abstract class Volume : MonoBehaviour
    {
        protected virtual void Start()
        {
            var c = GetComponent<Collider>();
            c.isTrigger = true;       
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            
        }
    
        protected virtual void OnTriggerExit(Collider other)
        {
            
        }
    }
}
