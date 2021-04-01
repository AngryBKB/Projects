using Framework.Core;

namespace Framework.Battle
{
    public class BattleEvent : Singleton<BattleEvent>
    {
        private readonly GameEvent<uint> gameEvent = new GameEvent<uint>();

        public bool AddEvent(uint key, OnEvent onEvent)
        {
            return gameEvent.AddEvent(key, onEvent);
        }

        public void RemoveEvent(uint key, OnEvent onEvent)
        {
            gameEvent.RemoveEvent(key, onEvent);
        }

        public void RemoveEvent(uint key)
        {
            gameEvent.RemoveEvent(key);
        }

        public void DispatchEvent(uint key, params object[] args)
        {
            gameEvent.DispatchEvent(key, args);
        }

        public void ClearEvent()
        {
            gameEvent.Clear();
        }

        protected override void OnDestroy()
        {
            gameEvent.Dispose();
            base.OnDestroy();
        }
    }
}