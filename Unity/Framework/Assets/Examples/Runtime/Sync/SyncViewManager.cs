using Examples.Lockstep;
using Framework.Core;

namespace Examples
{
    public class SyncViewManager : MonoSingletonNoCreate<SyncViewManager>
    {
        protected override void Awake()
        {
            base.Awake();
            LockstepManager.Instance.world.events.Add(LockstepEventType.SpawnUnit, OnSpawnUnit);
            LockstepManager.Instance.world.events.Add(LockstepEventType.DestroyUnit, OnDestroyUnit);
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

        protected override void OnDestroy()
        {
            LockstepManager.Instance.world.events.Remove(LockstepEventType.SpawnUnit, OnSpawnUnit);
            LockstepManager.Instance.world.events.Remove(LockstepEventType.DestroyUnit, OnDestroyUnit);
            base.OnDestroy();
        }
    }
}