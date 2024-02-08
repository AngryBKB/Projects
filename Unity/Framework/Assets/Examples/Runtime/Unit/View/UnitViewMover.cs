using UnityEngine;

namespace Examples
{
    public abstract class UnitViewMover : MonoBehaviour
    {
        protected Unit unit;
        protected Transform cachedTransform;
        protected LFloat lerpDeltaTime;

        private void Awake()
        {
            cachedTransform = transform;
        }

        public virtual void OnMoveSetup(Unit u)
        {
            unit = u;
        }

        public virtual void OnUnitMove()
        {
            
        }

        public virtual void OnMoveUpdate()
        {
            
        }

        public void SetLerpDeltaTime(LFloat deltaTime)
        {
            lerpDeltaTime = deltaTime;
        }

        public virtual void Dispose()
        {
            
        }
    }
}