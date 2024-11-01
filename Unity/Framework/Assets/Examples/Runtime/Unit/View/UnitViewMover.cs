using UnityEngine;

namespace Examples
{
    public abstract class UnitViewMover : MonoBehaviour
    {
        protected Unit unit;
        protected Transform cachedTransform;
        protected TransformComponent unitTransform;
        protected bool isStart;

        private void Awake()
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
            isStart = true;
        }

        public virtual void OnUnitMove()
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