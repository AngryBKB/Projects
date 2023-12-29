using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class LockstepManager : MonoSingletonNoCreate<LockstepManager>
    {
        [SerializeField]
        private UnitView unitViewClass;

        private readonly List<UnitView> views = new List<UnitView>();

        public void CreateView(Unit unit)
        {
            var view = Instantiate(unitViewClass);
            view.Setup(unit);

            views.Add(view);
        }

        public void RemoveView(Unit unit)
        {
            for (var i = 0; i < views.Count; i++)
            {
                var view = views[i];
                if (view.unit == unit)
                {
                    views.RemoveAt(i);
                    view.Dispose();
                    Destroy(view.gameObject);
                    break;
                }
            }
        }

        public void RemoveAllView()
        {
            foreach (var view in views)
            {
                view.Dispose();
                Destroy(view.gameObject);
            }
            
            views.Clear();
        }
    }
}