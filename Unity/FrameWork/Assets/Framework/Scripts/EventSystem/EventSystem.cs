using System.Collections.Generic;
using UnityEngine;

public delegate void OnEvent(EventType eventType, params object[] args);
public class EventSystem : Singleton<EventSystem> {
    private readonly Dictionary<EventType, EventWrap> allEventMap = new Dictionary<EventType, EventWrap>();

    private EventSystem() {
    }

    public bool Register(EventType eventType, OnEvent onEvent) {
        if (onEvent == null) throw new System.Exception("null event not allowed!");

        EventWrap eventWrap;
        if (!allEventMap.TryGetValue(eventType, out eventWrap)) {
            eventWrap = new EventWrap();
            allEventMap.Add(eventType, eventWrap);
        }
        
        if (!eventWrap.AddEvent(onEvent)) {
            Debug.LogWarning("Already Registered Event: " + eventType);
            return false;
        }

        return true;
    }

    public void Unregister(EventType eventType, OnEvent onEvent) {
        EventWrap eventWrap;
        if (allEventMap.TryGetValue(eventType, out eventWrap)) {
            eventWrap.RemoveEvent(onEvent);
        }
    }

    public void UnregisterAll(EventType eventType) {
        EventWrap eventWrap;
        if (allEventMap.TryGetValue(eventType, out eventWrap)) {
            eventWrap.RemoveAllEvent();
        }
        
        allEventMap.Clear();
    }

    public void Dispatch(EventType eventType, params object[] args) {
        EventWrap eventWrap;
        if (allEventMap.TryGetValue(eventType, out eventWrap)) {
            eventWrap.Action(eventType, args);
        }
    }

//        public void Dispatch(EventType eventType) {
//            EventWrap eventWrap;
//            if (allEventMap.TryGetValue(eventType, out eventWrap)) {
//                eventWrap.Action(eventType, null);
//            }
//        }

    /// <summary>
    /// same as EventSystem.Instance.Register(EventType eventType, OnEvent onEvent)
    /// </summary>
    /// <param name="eventType"></param>
    /// <param name="onEvent"></param>
    /// <returns></returns>
    public static void RegisterEvent(EventType eventType, OnEvent onEvent) {
        Instance.Register(eventType, onEvent);
    }

    /// <summary>
    /// same as EventSystem.Instance.Unregister(EventType eventType, OnEvent onEvent)
    /// </summary>
    /// <param name="eventType"></param>
    /// <param name="onEvent"></param>
    public static void UnregisterEvent(EventType eventType, OnEvent onEvent) {
        Instance.Unregister(eventType, onEvent);
    }

    /// <summary>
    /// same as EventSystem.Instance.UnregisterAll(EventType eventType)
    /// </summary>
    /// <param name="eventType"></param>
    public static void UnregisterAllEvent(EventType eventType) {
        Instance.UnregisterAll(eventType);
    }

    /// <summary>
    /// same as EventSystem.Instance.Dispatch(EventType eventType, params object[] args)
    /// </summary>
    /// <param name="eventType"></param>
    /// <param name="args"></param>
    public static void DispatchEvent(EventType eventType, params object[] args) {
        Instance.Dispatch(eventType, args);
    }

    /// <summary>
    /// same as EventSystem.Instance.Dispatch(EventType eventType)
    /// </summary>
    /// <param name="eventType"></param>
//        public static void DispatchEvent(EventType eventType) {
//            Instance.Dispatch(eventType);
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

        public void Action(EventType eventType, params object[] args) {
            foreach (var onEvent in events) {
                onEvent(eventType, args);
            }
        }
    }
}
