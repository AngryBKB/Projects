using UnityEngine;

namespace Platformer
{
    [DisallowMultipleComponent]
    public abstract class Volume : MonoBehaviour
    {
        protected virtual void Start()
        {
               
        }

        public void TriggerEnter(Collider other)
        {
            OnTriggerEnter(other);
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            
        }
        
        public virtual void TriggerExit(Collider other)
        {
            OnTriggerExit(other);
        }
    
        protected virtual void OnTriggerExit(Collider other)
        {
            
        }
    }
}
