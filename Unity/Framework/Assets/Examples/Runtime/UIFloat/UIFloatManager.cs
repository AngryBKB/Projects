using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    [DefaultExecutionOrder(10)]
    public class UIFloatManager : MonoSingleton<UIFloatManager>
    {
        [SerializeField]
        private UIFloat UIFloatClass;
        
        [SerializeField]
        private UpdateType updateType = UpdateType.LateUpdate;

        [SerializeField]
        private Transform root;

        private readonly List<UIFloat> uiFloats = new List<UIFloat>();
        private Camera cachedCamera;

        protected override void Init()
        {
            if (root == null)
            {
                GameEntry.ui.TryGetGroup(2, out var group);
                root = group.GetTransform();
            }
            
            cachedCamera = CameraManager.Instance.main.GetCamera();
            GameApplication.events.Add(ScreenEventType.ScreenResolutionChanged, ScreenResolutionChanged);
            
            // var uiRoot = FindObjectOfType<UIRoot>();
            // root = uiRoot.transform.Find("UI Layers/Back Layer");
            // cachedCamera = Camera.main;
        }
        
        protected virtual void Update()
        {
            if (updateType == UpdateType.Update)
            {
                OnUpdate();
            }
        }

        protected virtual void LateUpdate()
        {
            if (updateType == UpdateType.LateUpdate)
            {
                OnUpdate();
            }
        }

        protected virtual void FixedUpdate()
        {
            if (updateType == UpdateType.FixedUpdate)
            {
                OnUpdate();
            }
        }

        private void OnUpdate()
        {
            foreach (var uiFloat in uiFloats)
            {
                uiFloat.OnUpdate();
            }
        }

        private void ScreenResolutionChanged(object[] args)
        {
            foreach (var uiFloat in uiFloats)
            {
                uiFloat.ScreenResolutionChanged();
            }
        }

        public UIFloat Create()
        {
            var uiFloat = Instantiate(UIFloatClass, root);
            uiFloat.viewCam = cachedCamera;
            uiFloats.Add(uiFloat);
            return uiFloat;
        }

        public void Remove(UIFloat uiFloat)
        {
            if (uiFloat == null)
            {
                return;
            }

            uiFloats.Remove(uiFloat);
            Destroy(uiFloat.gameObject);
            Debug.LogError($"{nameof(UIFloat)} removed");
        }

        public void RemoveAll()
        {
            foreach (var uiFloat in uiFloats)
            {
                if (uiFloat != null)
                {
                    Destroy(uiFloat.gameObject);
                }
            }
            
            uiFloats.Clear();
        }

        protected override void OnDestroy()
        {
            RemoveAll();
            
            root = null;
            GameApplication.events.Remove(ScreenEventType.ScreenResolutionChanged, ScreenResolutionChanged);
            base.OnDestroy();
        }
    }
}