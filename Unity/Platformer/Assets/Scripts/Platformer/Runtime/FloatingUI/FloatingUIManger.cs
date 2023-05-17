using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class FloatingUIManger : MonoBehaviour
    {
        private static FloatingUIManger instance;
        private readonly Dictionary<UpdateMethod, List<FloatingUI>> floatingUIs = new Dictionary<UpdateMethod, List<FloatingUI>>();
        
        public static FloatingUIManger Get()
        {
            if (instance == null)
            {
                instance = FindObjectOfType<FloatingUIManger>();
                if (instance == null)
                {
                    var go = new GameObject(nameof(FloatingUIManger));
                    go.transform.SetParent(GameMode.Get().GetUISystem().GetCanvas().transform, false);
                    var rect = go.AddComponent<RectTransform>();
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    instance = go.AddComponent<FloatingUIManger>();
                }
            }
            
            return instance;
        }
        
        // private void Awake()
        // {
        //     if (instance == null)
        //     {
        //         instance = this;
        //     }
        //     else if (instance != this)
        //     {
        //         Destroy(gameObject);
        //     }
        // }

        public FloatingUI CreateFloatingUI(FloatingUI prefab)
        {
            var floatingUI = GameHelper.Instantiate(prefab, transform, false);
            floatingUI.OnCreate();
            if (!floatingUIs.TryGetValue(floatingUI.GetUpdateMethod(), out var floatings))
            {
                floatings = new List<FloatingUI>();
                floatingUIs.Add(floatingUI.GetUpdateMethod(), floatings);
            }

            floatings.Add(floatingUI);
            return floatingUI;
        }

        public bool RemoveFloatingUI(FloatingUI floatingUI)
        {
            floatingUI.OnRemove();
            if (floatingUIs.TryGetValue(floatingUI.GetUpdateMethod(), out var floatings))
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
            if (floatingUIs.TryGetValue(method, out var floatings))
            {
                foreach (var floating in floatings)
                {
                    floating.OnUpdate(deltaTime);
                }
            }
        }
    }
}