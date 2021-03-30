using System.Collections.Generic;

namespace Framework
{
    public class GameEvent<T>
    {
        private readonly Dictionary<T, EventWrap> eventWraps = new Dictionary<T, EventWrap>();

        public bool AddEvent(T key, OnEvent callback)
        {
            if (!eventWraps.TryGetValue(key, out var eventWrap))
            {
                eventWrap = new EventWrap();
                eventWraps.Add(key, eventWrap);
            }
            
            return eventWrap.Add(callback);
        }

        public void RemoveEvent(T key, OnEvent callback)
        {
            if (!eventWraps.TryGetValue(key, out var eventWrap))
            {
                return;
            }

            if (eventWrap.Remove(callback))
            {
                return;
            }

            eventWraps.Remove(key);
        }
        
        public void RemoveEvent(T key)
        {
            eventWraps.Remove(key);
        }

        public void DispatchEvent(T key, params object[] args)
        {
            if (eventWraps.TryGetValue(key, out var eventWrap))
            {
                eventWrap.Action(args);
            }
        }
        
        public void Clear()
        {
            eventWraps.Clear();
        }

        public void Dispose()
        {
            Clear();
        }
    }
}