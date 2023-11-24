using System.Collections.Generic;

namespace Platformer.Example
{
    public class GameEvent<T>
    {
        private readonly Dictionary<T, EventContainer> eventContainers = new Dictionary<T, EventContainer>();
        
        public delegate void OnEvent(params object[] args);

        public bool Add(T key, OnEvent onEvent)
        {
            if (!eventContainers.TryGetValue(key, out var container))
            {
                container = new EventContainer();
                eventContainers.Add(key, container);
            }

            return container.Add(onEvent);
        }

        public void Remove(T key, OnEvent onEvent)
        {
            if (!eventContainers.TryGetValue(key, out var container))
            {
                return;
            }

            if (container.Remove(onEvent))
            {
                return;
            }

            eventContainers.Remove(key);
        }
        
        public void Remove(T key)
        {
            eventContainers.Remove(key);
        }

        public void Dispatch(T key, params object[] args)
        {
            if (eventContainers.TryGetValue(key, out var container))
            {
                container.Action(args);
            }
        }

        public void Clear()
        {
            eventContainers.Clear();
        }

        public void Dispose()
        {
            Clear();
        }
        
        private class EventContainer
        {
            private readonly HashSet<OnEvent> events = new HashSet<OnEvent>();

            public bool Add(OnEvent onEvent)
            {
                return events.Add(onEvent);
            }

            public bool Remove(OnEvent onEvent)
            {
                events.Remove(onEvent);
                return events.Count > 0;
            }

            public void RemoveAll()
            {
                events.Clear();
            }

            public void Action(params object[] args)
            {
                foreach (var onEvent in events)
                {
                    onEvent.Invoke(args);
                }
            }
        }
    }
}