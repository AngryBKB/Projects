using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class FloatingUIManger : MonoBehaviour
    {
        private static FloatingUIManger instance;
        private readonly Dictionary<int, List<FloatingUI>> floatingUIs = new Dictionary<int, List<FloatingUI>>();
        
        public static FloatingUIManger Get()
        {
            return instance;
        }
        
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
            var floatingUI = GameHelper.Instantiate(prefab, transform, false);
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
            OnUpdate(UpdateMethod.Update, Time.deltaTime);
        }

        private void LateUpdate()
        {
            OnUpdate(UpdateMethod.LateUpdate, Time.deltaTime);
        }

        private void FixedUpdate()
        {
            OnUpdate(UpdateMethod.FixedUpdate, Time.deltaTime);
        }

        private void CustomUpdate(float deltaTime)
        {
            OnUpdate(UpdateMethod.Custom, deltaTime);
        }

        private void OnUpdate(UpdateMethod method, float deltaTime)
        {
            if (floatingUIs.TryGetValue((int) method, out var floatings))
            {
                foreach (var floating in floatings)
                {
                    floating.OnUpdate(deltaTime);
                }
            }
        }
    }
}