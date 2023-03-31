using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(Collider))]
    public abstract class Volume : MonoBehaviour
    {
        protected virtual void Start()
        {
               
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            
        }
    
        protected virtual void OnTriggerExit(Collider other)
        {
            
        }
    }
}
