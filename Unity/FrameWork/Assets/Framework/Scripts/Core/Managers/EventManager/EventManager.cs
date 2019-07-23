using System;
using UnityEngine;
using System.Collections.Generic;

public sealed class EventManager : Manager<EventManager> {
    private readonly Dictionary<Enum, EventWrap> allEventWraps = new Dictionary<Enum, EventWrap>();

    private EventManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        callback?.Invoke();
    }

    public bool Register(Enum key, OnEvent onEvent) {
        if (onEvent == null) {
            throw new Exception("[Event Manager:Register]null event not allowed!");
        }

        if (!allEventWraps.TryGetValue(key, out var eventWrap)) {
            eventWrap = PoolManager.Instance.GetClass<EventWrap>();
            allEventWraps.Add(key, eventWrap);
        }
        
        if (!eventWrap.AddEvent(onEvent)) {
            Debug.LogWarning("[Event Manager:Register]Already registered same event: " + key);
            return false;
        }

        return true;
    }

    public void Unregister(Enum key, OnEvent onEvent) {
        if (allEventWraps.TryGetValue(key, out var eventWrap)) {
            if (eventWrap.RemoveEvent(onEvent)) {
                allEventWraps.Remove(key);
                PoolManager.Instance.ReleaseClass(eventWrap);
            }
        }
    }

    public void UnregisterAllEvent(Enum key) {
        if (allEventWraps.TryGetValue(key, out var eventWrap)) {
            eventWrap.RemoveAllEvent();
            allEventWraps.Remove(key);
            PoolManager.Instance.ReleaseClass(eventWrap);
        }
    }

    public void UnregisterAllEvent() {
        foreach (var eventWrap in allEventWraps.Values) {
            eventWrap.RemoveAllEvent();
            PoolManager.Instance.ReleaseClass(eventWrap);
        }
        
        allEventWraps.Clear();
    }

    public void Dispatch(Enum key, params object[] args) {
        if (allEventWraps.TryGetValue(key, out var eventWrap)) {
            eventWrap.Action(args);
        }
    }

    public override void Dispose() {
        Instance.UnregisterAllEvent();
        
        base.Dispose();
    }

    /// <summary>
    /// same as EventManager.Instance.Register(Enum key, OnEvent onEvent)
    /// </summary>
    /// <param name="key"></param>
    /// <param name="onEvent"></param>
    /// <returns></returns>
    public static bool RegisterEvent(Enum key, OnEvent onEvent) {
        return Instance.Register(key, onEvent);
    }

    /// <summary>
    /// same as EventManager.Instance.Unregister(Enum key, OnEvent onEvent)
    /// </summary>
    /// <param name="key"></param>
    /// <param name="onEvent"></param>
    public static void UnregisterEvent(Enum key, OnEvent onEvent) {
        Instance.Unregister(key, onEvent);
    }

    /// <summary>
    /// same as EventManager.Instance.UnregisterAllEvent(Enum key)
    /// </summary>
    /// <param name="key"></param>
    public static void UnregisterAll(Enum key) {
        Instance.UnregisterAllEvent(key);
    }

    /// <summary>
    /// same as EventManager.Instance.UnregisterAllEvent();
    /// </summary>
    public static void UnregisterAll() {
        Instance.UnregisterAllEvent();
    }

    /// <summary>
    /// same as EventManager.Instance.Dispatch(Enum key, params object[] args)
    /// </summary>
    /// <param name="key"></param>
    /// <param name="args"></param>
    public static void DispatchEvent(Enum key, params object[] args) {
        Instance.Dispatch(key, args);
    }

    private class EventWrap : ReusableClass {
        private readonly HashSet<OnEvent> events = new HashSet<OnEvent>();

        protected override void OnSpawn(params object[] args) {
            events.Clear();
        }

        private EventWrap() {
            
        }

        public bool AddEvent(OnEvent onEvent) {
            return events.Add(onEvent);
        }

        public bool RemoveEvent(OnEvent onEvent) {
            events.Remove(onEvent);
            return events.Count == 0;
        }

        public void RemoveAllEvent() {
            events.Clear();
        }

        public void Action(params object[] args) {
            foreach (var onEvent in events) {
                onEvent(args);
            }
        }
    }
}
