using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class UnitViewManager : MonoSingletonNoCreate<UnitViewManager>
    {
        [SerializeField]
        private UnitView unitViewClass;

        [SerializeField]
        private Transform unitParent;
        
        private readonly List<UnitView> views = new List<UnitView>();
        public UnitView Create(Unit unit)
        {
            var view = Instantiate(unitViewClass, unitParent);
            view.OnCreate(unit);
            views.Add(view);

            return view;
        }

        public void Remove(Unit unit)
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

        public void RemoveAll()
        {
            foreach (var view in views)
            {
                if (view != null)
                {
                    view.Dispose();
                    Destroy(view.gameObject);
                }
            }
            
            views.Clear();
        }

        public void OnUpdate()
        {
            foreach (var view in views)
            {
                view.OnUpdate();
            }
        }

        protected override void OnDestroy()
        {
            RemoveAll();
            base.OnDestroy();
        }
    }
}