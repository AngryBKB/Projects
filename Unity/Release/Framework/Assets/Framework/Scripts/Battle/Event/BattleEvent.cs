using Framework.Core;

namespace Framework.Battle
{
    public static class BattleEvent
    {
        private static readonly GameEvent<uint> gameEvent = new GameEvent<uint>();

        public static void Init()
        {
            ClearEvent();
        }
        
        public static bool AddEvent(uint key, OnEvent onEvent)
        {
            return gameEvent.AddEvent(key, onEvent);
        }

        public static void RemoveEvent(uint key, OnEvent onEvent)
        {
            gameEvent.RemoveEvent(key, onEvent);
        }

        public static void RemoveEvent(uint key)
        {
            gameEvent.RemoveEvent(key);
        }

        public static void DispatchEvent(uint key, params object[] args)
        {
            gameEvent.DispatchEvent(key, args);
        }

        public static void ClearEvent()
        {
            gameEvent.Clear();
        }

        public static void Clear()
        {
            ClearEvent();
        }
    }
}