using Examples.Lockstep;
using Framework.Core;

namespace Examples
{
    public class SyncViewManager : MonoSingletonNoCreate<SyncViewManager>
    {
        private LockstepWorld world;
        protected override void Awake()
        {
            base.Awake();
            world = LockstepManager.Instance.world;
            world.events.Add(LockstepEventType.SpawnUnit, OnSpawnUnit);
            world.events.Add(LockstepEventType.DestroyUnit, OnDestroyUnit);
            world.events.Add(LockstepEventType.Start, OnStart);
        }

        private static void OnStart(params object[] args)
        {
            
        }

        private static void OnSpawnUnit(params object[] args)
        {
            var unit = args[0] as Unit;
            if (unit != null)
            {
                CreateView(unit);
            }
        }

        private static void OnDestroyUnit(params object[] args)
        {
            var unit = args[0] as Unit;
            if (unit != null)
            {
                RemoveView(unit);
            }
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
            if (UnitViewManager.Instance != null)
            {
                UnitViewManager.Instance.RemoveAll();
            }

            if (UIFloatManager.Instance != null)
            {
                UIFloatManager.Instance.RemoveAll();
            }
        }

        private void Update()
        {
            if (world.state == WorldState.Running)
            {
                UnitViewManager.Instance.OnUpdate();
            }
        }

        protected override void OnDestroy()
        {
            world.events.Remove(LockstepEventType.SpawnUnit, OnSpawnUnit);
            world.events.Remove(LockstepEventType.DestroyUnit, OnDestroyUnit);
            world.events.Remove(LockstepEventType.Start, OnStart);
            world = null;
            base.OnDestroy();
        }
    }
}