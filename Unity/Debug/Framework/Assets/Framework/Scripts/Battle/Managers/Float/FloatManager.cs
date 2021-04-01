using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using EventType = Framework.Core.EventType;

namespace Framework.Battle
{
    public class FloatManager : Singleton<FloatManager>
    {
        public readonly List<FloatTracker> trackers = new List<FloatTracker>();
        private Transform root;

        protected override void OnAwake()
        {
            base.OnAwake();
            root = UIManager.Instance.uiRoot.GetPanel("Back");
            EventManager.Add(EventType.ScreenResolutionChanged, ScreenResolutionChanged);
        }

        private void ScreenResolutionChanged(object[] args)
        {
            foreach (var tracker in trackers)
            {
                tracker.ScreenResolutionChanged();
            }
        }
        
        public T Get<T>(string path, Camera camera, Transform target, Vector3 targetOffset, Vector3 screenOffset) where T : FloatTracker
        {
            var tracker = PoolManager.Instance.GetObject<T>(path, root, camera, target, targetOffset, screenOffset);
            trackers.Add(tracker);
            return tracker;
        }

        public T Get<T>(string path, Camera camera, Transform target) where T : FloatTracker
        {
            return Get<T>(path, camera, target, Vector3.zero, Vector3.zero);
        }

        public void Release(FloatTracker tracker)
        {
            trackers.Remove(tracker);
            PoolManager.Instance.ReleaseObject(tracker);
        }

        protected override void OnDestroy()
        {
            foreach (var tracker in trackers)
            {
                PoolManager.Instance.ReleaseObject(tracker);
            }
            
            root = null;
            trackers.Clear();
            EventManager.Remove(EventType.ScreenResolutionChanged, ScreenResolutionChanged);
            base.OnDestroy();
        }
    }
}