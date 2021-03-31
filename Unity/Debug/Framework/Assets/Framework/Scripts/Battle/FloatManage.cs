using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using EventType = Framework.Core.EventType;

namespace Framework.Battle
{
    public static class FloatManage
    {
        public static readonly List<FloatTracker> trackers = new List<FloatTracker>();
        private static Transform parent;

        public static void Init()
        {
            parent = UIManager.Instance.uiRoot.GetPanel("Back");
            EventManager.Add(EventType.ScreenResolutionChanged, ScreenResolutionChanged);
        }

        private static void ScreenResolutionChanged(object[] args)
        {
            foreach (var tracker in trackers)
            {
                tracker.CaluateOffset();
            }
        }
        
        public static T Get<T>(string path, Camera camera, Transform target, Vector3 targetOffset, Vector3 screenOffset) where T : FloatTracker
        {
            var tracker = PoolManager.Instance.GetObject<T>(path, parent, camera, target, targetOffset, screenOffset);
            trackers.Add(tracker);
            return tracker;
        }

        public static T Get<T>(string path, Camera camera, Transform target) where T : FloatTracker
        {
            var tracker = PoolManager.Instance.GetObject<T>(path, parent, camera, target, Vector3.zero, Vector3.zero);
            trackers.Add(tracker);
            return tracker;
        }

        public static void Release(FloatTracker tracker)
        {
            trackers.Remove(tracker);
            PoolManager.Instance.ReleaseObject(tracker);
        }

        public static void Clear()
        {
            parent = null;
            foreach (var tracker in trackers)
            {
                PoolManager.Instance.ReleaseObject(tracker);
            }
            
            trackers.Clear();
            EventManager.Remove(EventType.ScreenResolutionChanged, ScreenResolutionChanged);
        }
    }
}