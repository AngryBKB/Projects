using Examples.Lockstep;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public partial class UnitView : MonoBehaviour
    {
        public Unit unit { get; private set; }
        private Transform cachedTransform;
        public UnitViewMover mover { get; private set; }
        
        private void Awake()
        {
            cachedTransform = transform;
        }

        public virtual void OnCreate(Unit u)
        {
            unit = u;
            name = unit.userName;
            
            unit.onAfterTick += OnAfterTick;
            mover = RequireMover();
            mover.OnCreate(unit);

            LockstepManager.Instance.world.events.Add(LockstepEventType.Start, OnStartEvent);
        }

        private void OnStartEvent(params object[] args)
        {
            OnStart();
        }

        protected virtual void OnStart()
        {
            mover.OnStart();
        }

        protected virtual UnitViewMover RequireMover()
        {
            return gameObject.RequireComponent<UnitViewProxyMover>();
        }
        
        public void OnUpdate()
        {
            mover.OnUpdate();
        }

        private void OnAfterTick()
        {
            mover.OnUnitMove();
        }

        public void Dispose()
        {
            LockstepManager.Instance.world.events.Remove(LockstepEventType.Start, OnStartEvent);
            unit.onAfterTick -= OnAfterTick;

            if (uiFloat != null)
            {
                UIFloatManager.Instance.Remove(uiFloat);
            }

            mover.Dispose();
        }
    }
}