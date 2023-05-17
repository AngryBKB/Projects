using System.Collections.Generic;

namespace Platformer.Example
{
    public delegate void OnEvent(params object[] args);
    
    public class GameEvent<T>
    {
        private readonly Dictionary<T, EventContainer> eventContainers = new Dictionary<T, EventContainer>();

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

        public void TryDispatch(T key, params object[] args)
        {
            if (eventContainers.TryGetValue(key, out var container))
            {
                container.TryAction(args);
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
    }
}