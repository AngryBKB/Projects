using UnityEngine;

namespace Examples
{
    public abstract class UnitViewMover : MonoBehaviour
    {
        protected Unit unit;
        protected Transform cachedTransform;
        protected TransformComponent unitTransform;

        protected virtual void Awake()
        {
            cachedTransform = transform;
        }

        public virtual void OnCreate(Unit u)
        {
            unit = u;
            unitTransform = u.transform;
        }
        
        public virtual void OnStart()
        {
            
        }
        
        public virtual void OnAfterTick()
        {
            
        }

        public virtual void OnUpdate()
        {
            
        }
        
        public virtual void Dispose()
        {
 
        }
    }
}