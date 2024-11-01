using Examples.Lockstep;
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
            unit.onAfterTick += OnAfterTick;
            mover = RequireMover();
            mover.OnCreate(unit);

            LockstepManager.instance.world.events.Add(LockstepEventType.Start, OnStartEvent);
        }

        private void OnStartEvent(params object[] args)
        {
            OnStart();
        }
        
        public virtual void OnStart()
        {
            mover.OnStart();
        }

        protected virtual UnitViewMover RequireMover()
        {
            UnitViewMover m;
            if (unit.isLocalPlayer)
            {
                m = gameObject.AddComponent<UnitViewProxyMover>();
            }
            else
            {
                m = gameObject.AddComponent<UnitViewSimulateMover>();
            }

            return m;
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
            LockstepManager.instance.world.events.Remove(LockstepEventType.Start, OnStartEvent);
            unit.onAfterTick -= OnAfterTick;
            mover.Dispose();
        }
    }
}