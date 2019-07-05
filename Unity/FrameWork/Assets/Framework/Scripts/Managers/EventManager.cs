using System;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : Manager<EventManager> {
    private readonly Dictionary<Enum, EventWrap> allEventMap = new Dictionary<Enum, EventWrap>();

    private EventManager() {
        
    }

    public bool Register(Enum key, OnEvent onEvent) {
        if (onEvent == null) {
            throw new System.Exception("null event not allowed!");
        }

        if (!allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap = new EventWrap();
            allEventMap.Add(key, eventWrap);
        }
        
        if (!eventWrap.AddEvent(onEvent)) {
            Debug.LogWarning("Already Registered Event: " + key);
            return false;
        }

        return true;
    }

    public void Unregister(Enum key, OnEvent onEvent) {
        if (allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap.RemoveEvent(onEvent);
        }
    }

    public void UnregisterAll(Enum key) {
        if (allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap.RemoveAllEvent();
        }
        
        allEventMap.Clear();
    }

    public void Dispatch(Enum key, params object[] args) {
        if (allEventMap.TryGetValue(key, out var eventWrap)) {
            eventWrap.Action(key, args);
        }
    }

//        public void Dispatch(EventType eventType) {
//            EventWrap eventWrap;
//            if (allEventMap.TryGetValue(eventType, out eventWrap)) {
//                eventWrap.Action(eventType, null);
//            }
//        }

    public override void Dispose() {
        foreach (var eventWrap in allEventMap.Values) {
            eventWrap.Dispose();
        }
        
        allEventMap.Clear();
        
        base.Dispose();
    }

    /// <summary>
    /// same as EventSystem.Instance.Register(Enum key, OnEvent onEvent)
    /// </summary>
    /// <param name="key"></param>
    /// <param name="onEvent"></param>
    /// <returns></returns>
    public static void RegisterEvent(Enum key, OnEvent onEvent) {
        Instance.Register(key, onEvent);
    }

    /// <summary>
    /// same as EventSystem.Instance.Unregister(Enum key, OnEvent onEvent)
    /// </summary>
    /// <param name="key"></param>
    /// <param name="onEvent"></param>
    public static void UnregisterEvent(Enum key, OnEvent onEvent) {
        Instance.Unregister(key, onEvent);
    }

    /// <summary>
    /// same as EventSystem.Instance.UnregisterAll(Enum eventType)
    /// </summary>
    /// <param name="eventType"></param>
    public static void UnregisterAllEvent(Enum key) {
        Instance.UnregisterAll(key);
    }

    /// <summary>
    /// same as EventSystem.Instance.Dispatch(Enum key, params object[] args)
    /// </summary>
    /// <param name="eventType"></param>
    /// <param name="args"></param>
    public static void DispatchEvent(Enum key, params object[] args) {
        Instance.Dispatch(key, args);
    }

    /// <summary>
    /// same as EventSystem.Instance.Dispatch(Enum key)
    /// </summary>
    /// <param name="eventType"></param>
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

        public void Action(Enum key, params object[] args) {
            foreach (var onEvent in events) {
                onEvent(key, args);
            }
        }

        public void Dispose() {
            events.Clear();
        }
    }
}
