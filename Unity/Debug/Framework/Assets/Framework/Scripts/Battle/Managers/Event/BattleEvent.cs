using Framework.Core;

namespace Framework.Battle
{
    public class BattleEvent : Singleton<BattleEvent>
    {
        private readonly GameEvent<uint> gameEvent = new GameEvent<uint>();

        public bool AddEvent(uint key, OnEvent onEvent)
        {
            return gameEvent.Add(key, onEvent);
        }

        public void RemoveEvent(uint key, OnEvent onEvent)
        {
            gameEvent.Remove(key, onEvent);
        }

        public void RemoveEvent(uint key)
        {
            gameEvent.Remove(key);
        }

        public void DispatchEvent(uint key, params object[] args)
        {
            gameEvent.Dispatch(key, args);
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