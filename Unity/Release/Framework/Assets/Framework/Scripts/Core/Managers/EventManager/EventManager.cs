using System;

namespace Framework.Core
{
    public sealed class EventManager : Manager<EventManager>
    {
        private readonly GameEvent<Enum> gameEvent = new GameEvent<Enum>();

        private EventManager()
        {
        }

        public bool AddEvent(Enum key, OnEvent onEvent)
        {
            return gameEvent.AddEvent(key, onEvent);
        }

        public void RemoveEvent(Enum key, OnEvent onEvent)
        {
            gameEvent.RemoveEvent(key, onEvent);
        }

        public void RemoveEvent(Enum key)
        {
            gameEvent.RemoveEvent(key);
        }

        public void DispatchEvent(Enum key, params object[] args)
        {
            gameEvent.DispatchEvent(key, args);
        }

        public void ClearEvent()
        {
            gameEvent.Clear();
        }

        public override void Dispose()
        {
            gameEvent.Dispose();
            base.Dispose();
        }
    
        public static bool Add(Enum key, OnEvent onEvent)
        {
            return Instance.AddEvent(key, onEvent);
        }

        public static void Remove(Enum key, OnEvent onEvent)
        {
            Instance.RemoveEvent(key, onEvent);
        }

        public static void Remove(Enum key)
        {
            Instance.RemoveEvent(key);
        }

        public static void Dispatch(Enum key, params object[] args)
        {
            Instance.DispatchEvent(key, args);
        }
        
        public static void Clear()
        {
            Instance.ClearEvent();
        }
    }
}
