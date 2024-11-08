using Examples.Lockstep;
using Framework.Core;

namespace Examples
{
    public class SyncViewManager : MonoSingletonNoCreate<SyncViewManager>
    {
        protected override void Awake()
        {
            base.Awake();
            LockstepManager.instance.world.events.Add(LockstepEventType.SpawnUnit, OnSpawnUnit);
        }

        private void OnSpawnUnit(params object[] args)
        {
            var unit = args[0] as Unit;
            if (unit != null)
            {
                CreateView(unit);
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
            LockstepManager.instance.world.events.Remove(LockstepEventType.SpawnUnit, OnSpawnUnit);
            base.OnDestroy();
        }
    }
}