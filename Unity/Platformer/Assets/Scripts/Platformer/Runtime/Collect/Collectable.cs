using UnityEngine;

namespace Platformer
{
    public class Collectable : Volume
    {
        protected virtual void OnCollect(ICollector collector)
        {
            Destroy(gameObject);
        }
        
        protected override void OnTriggerEnter(Collider other)
        {
            base.OnTriggerEnter(other);
            if (other.TryGetComponent(out ICollector collector))
            {
                OnCollect(collector);
            }
        }
    }
}