using System;
using UnityEngine;
using System.Collections.Generic;

public sealed class EventManager : Manager<EventManager> {
    private readonly Dictionary<Enum, EventWrap> allEventMap = new Dictionary<Enum, EventWrap>();

    private EventManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        callback?.Invoke();
    }

    public bool Register(Enum key, OnEvent onEvent) {
        if (onEvent == null) {
            throw new Exception("null event not allowed!");
        }

        if (!allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap = new EventWrap();
            allEventMap.Add(key, eventWrap);
        }
        
        if (!eventWrap.AddEvent(onEvent)) {
            Debug.LogWarning("Already registered same event: " + key);
            return false;
        }

        return true;
    }

    public void Unregister(Enum key, OnEvent onEvent) {
        if (allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap.RemoveEvent(onEvent);
        }
    }

    public void UnregisterAllEvent(Enum key) {
        if (allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap.RemoveAllEvent();
            allEventMap.Remove(key);
        }
    }

    public void UnregisterAllEvent() {
        foreach (var eventWrap in allEventMap.Values) {
            eventWrap.RemoveAllEvent();
        }
        
        allEventMap.Clear();
    }

    public void Dispatch(Enum key, params object[] args) {
        if (allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap.Action(args);
        }
    }

//        public void Dispatch(EventType eventType) {
//            EventWrap eventWrap;
//            if (allEventMap.TryGetValue(eventType, out eventWrap)) {
//                eventWrap.Action(eventType, null);
//            }
//        }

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

    /// <summary>
    /// same as EventManager.Instance.Dispatch(Enum key)
    /// </summary>
    /// <param name="key"></param>
//        public static void DispatchEvent(Enum key) {
//            Instance.Dispatch(key);
//        }

    private class EventWrap {
        private readonly HashSet<OnEvent> events = new HashSet<OnEvent>();

        public bool AddEvent(OnEvent onEvent) {
            return events.Add(onEvent);
        }

        public void RemoveEvent(OnEvent onEvent) {
            events.Remove(onEvent);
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
