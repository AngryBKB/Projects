using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class FloatingUIManger : MonoBehaviour
    {
        private static FloatingUIManger instance;
        private readonly Dictionary<int, List<FloatingUI>> floatingUIs = new Dictionary<int, List<FloatingUI>>();

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public FloatingUI CreateFloatingUI(FloatingUI prefab)
        {
            var floatingUI = Instantiate(prefab, transform, false);
            floatingUI.OnCreate();
            if (!floatingUIs.TryGetValue((int)floatingUI.GetUpdateMethod(), out var floatings))
            {
                floatings = new List<FloatingUI>();
                floatingUIs.Add((int)floatingUI.GetUpdateMethod(), floatings);
            }

            floatings.Add(floatingUI);
            return floatingUI;
        }

        public bool RemoveFloatingUI(FloatingUI floatingUI)
        {
            floatingUI.OnRemove();
            if (floatingUIs.TryGetValue((int)floatingUI.GetUpdateMethod(), out var floatings))
            {
                return floatings.Remove(floatingUI);
            }
            
            return false;
        }
        
        private void Update()
        {
            OnUpdate(UpdateMethod.Update);
        }

        private void LateUpdate()
        {
            OnUpdate(UpdateMethod.LateUpdate);
        }

        private void FixedUpdate()
        {
            OnUpdate(UpdateMethod.FixedUpdate);
        }

        private void OnUpdate(UpdateMethod method)
        {
            if (floatingUIs.TryGetValue((int) method, out var floatings))
            {
                foreach (var floating in floatings)
                {
                    floating.OnUpdate();
                }
            }
        }

        public static FloatingUIManger Get()
        {
            return instance;
        }
    }
}