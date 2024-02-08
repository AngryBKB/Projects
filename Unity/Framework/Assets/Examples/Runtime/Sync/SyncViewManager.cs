using Framework.Core;

namespace Examples
{
    public class SyncViewManager : MonoSingletonNoCreate<SyncViewManager>
    {
        public static void CreateView(Unit unit, LFloat deltaTime)
        {
            var view = UnitViewManager.Instance.Create(unit);
            view.mover.SetLerpDeltaTime(deltaTime);
            var uiFloat = UIFloatManager.Instance.Create();
            view.SetUIFloat(uiFloat);
        }

        public static void RemoveView(Unit unit)
        {
            var view = UnitViewManager.Instance.Remove(unit);
            if (view != null)
            {
                UIFloatManager.Instance.Remove(view.uiFloat);
            }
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
    }
}