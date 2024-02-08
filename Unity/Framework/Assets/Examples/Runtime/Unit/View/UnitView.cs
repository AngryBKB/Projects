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
        
        public virtual void Setup(Unit u)
        {
            unit = u;
            unit.onTick += OnTick;

            mover = RequireMover();
            mover.OnMoveSetup(unit);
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
            if (unit.isLocalPlayer)
            {
                HandlePlayerInput();
            }
            
            mover.OnMoveUpdate();
        }

        protected virtual void HandlePlayerInput()
        {
            
        }
        
        private void OnTick()
        {
            mover.OnUnitMove();
        }

        public void Dispose()
        {
            unit.onTick -= OnTick;
            mover.Dispose();
        }
    }
}