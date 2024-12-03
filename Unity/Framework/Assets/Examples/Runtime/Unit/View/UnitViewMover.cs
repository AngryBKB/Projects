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
            unit.onAfterTick += OnAfterTick;
            unitTransform = u.transform;
        }
        
        public virtual void OnStart()
        {
            
        }

        protected virtual void OnAfterTick()
        {
            
        }

        public virtual void OnUpdate()
        {
            
        }
        
        public virtual void Dispose()
        {
            if (unit != null)
            {
                unit.onAfterTick -= OnAfterTick;
                unit = null;
            }
        }
    }
}