using System;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.Core
{
    public class EventBus : IDisposable
    {
        private readonly Dictionary<Type, IEventHandlerSet> eventHandlerSets = new Dictionary<Type, IEventHandlerSet>();
        
        public Subscription<T> Subscribe<T>(EventHandler<T> handler) where T : struct
        {
            if (handler == null)
            {
                Log.Warning("Subscribe: handler is null, ignored.", null, nameof(EventBus));
                return default;
            }
            
            var eventHandlerSet = GetHandlerSet<T>(true);
            if (eventHandlerSet.Add(handler))
            {
                return new Subscription<T>(this, handler);
            }
            
            return default;
        }
        
        public void Unsubscribe<T>(EventHandler<T> handler) where T : struct
        {
            if (handler == null)
            {
                return;
            }
            
            var eventHandlerSet = GetHandlerSet<T>();
            if (eventHandlerSet != null)
            {
                eventHandlerSet.Remove(handler);
                CheckRemoveEmptySet(eventHandlerSet);
            }
        }
        
        public void Publish<T>(in T arg) where T : struct
        {
            var eventHandlerSet = GetHandlerSet<T>();
            if (eventHandlerSet != null)
            {
                eventHandlerSet.Publish(arg);
                CheckRemoveEmptySet(eventHandlerSet);
            }
        }

        public void Clear<T>() where T : struct
        {
            var eventHandlerSet = GetHandlerSet<T>();
            if (eventHandlerSet != null)
            {
                eventHandlerSet.Clear();
            }
        }

        private void CheckRemoveEmptySet<T>(EventHandlerSet<T> eventHandlerSet) where T : struct
        {
            if (eventHandlerSet != null && !eventHandlerSet.isPublishing && eventHandlerSet.handlerCount <= 0)
            {
                eventHandlerSets.Remove(typeof(T));
            }
        }
        
        public void ClearAll()
        {
            foreach (var eventHandlerSet in eventHandlerSets.Values)
            {
                eventHandlerSet.Dispose();
            }
            
            eventHandlerSets.Clear();
        }
        
        private EventHandlerSet<T> GetHandlerSet<T>(bool createIfNotExist = false) where T : struct
        {
            var type = typeof(T);
            if (!eventHandlerSets.TryGetValue(type, out var eventHandlerSet))
            {
                if (createIfNotExist)
                {
                    eventHandlerSet = new EventHandlerSet<T>();
                    eventHandlerSets[type] = eventHandlerSet;
                }
            }
            
            return (EventHandlerSet<T>)eventHandlerSet;
        }
        
        public void Dispose()
        {
            ClearAll();
        }
    }
}