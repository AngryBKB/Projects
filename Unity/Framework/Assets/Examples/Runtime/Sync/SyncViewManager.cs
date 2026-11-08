using Examples.Lockstep;
using Framework.Core;

namespace Examples
{
    public class SyncViewManager : MonoSingleton<SyncViewManager>
    {
        private LockstepWorld world;
        protected override void Init()
        {
            world = LockstepManager.Instance.world;
            world.eventBus.Subscribe<LockstepStartEvent>(OnStart);
            world.eventBus.Subscribe<LockstepSpawnUnitEvent>(OnSpawnUnit);
            world.eventBus.Subscribe<LockstepDestroyUnitEvent>(OnDestroyUnit);
        }

        private static void OnStart(in LockstepStartEvent arg)
        {
            
        }

        private static void OnSpawnUnit(in LockstepSpawnUnitEvent arg)
        {
            CreateView(arg.unit);
        }

        private static void OnDestroyUnit(in LockstepDestroyUnitEvent arg)
        {
            RemoveView(arg.unit);
        }

        public static void CreateView(Unit unit)
        {
            var view = UnitViewManager.Instance.Create(unit);
            var uiFloat = UIFloatManager.Instance.Create();
            view.SetUIFloat(uiFloat);
        }

        public static void RemoveView(Unit unit)
        {
            UnitViewManager.Instance.Remove(unit);
        }
        
        public static void RemoveAll()
        {
            if (UnitViewManager.hasInstance)
            {
                UnitViewManager.Instance.RemoveAll();
            }

            if (UIFloatManager.hasInstance)
            {
                UIFloatManager.Instance.RemoveAll();
            }
        }

        private void Update()
        {
            if (world.worldState == WorldState.Running)
            {
                UnitViewManager.Instance.OnUpdate();
            }
        }

        protected override void OnDestroy()
        {
            world.eventBus.Unsubscribe<LockstepDestroyUnitEvent>(OnDestroyUnit);
            world.eventBus.Unsubscribe<LockstepSpawnUnitEvent>(OnSpawnUnit);
            world.eventBus.Unsubscribe<LockstepStartEvent>(OnStart);
            world = null;
            base.OnDestroy();
        }
    }
}