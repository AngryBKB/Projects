using System.Collections.Generic;

namespace Framework.Core
{
    internal class EventWrap : ReusableClass
    {
        private readonly HashSet<OnEvent> events = new HashSet<OnEvent>();
        
        private EventWrap()
        {
        }
        
        protected override void OnUnspawn()
        {
            events.Clear();
        }

        public bool AddEvent(OnEvent onEvent)
        {
            return events.Add(onEvent);
        }

        public bool RemoveEvent(OnEvent onEvent)
        {
            events.Remove(onEvent);
            return events.Count > 0;
        }

        public void RemoveAllEvent()
        {
            events.Clear();
        }

        public void Action(params object[] args)
        {
            foreach (var onEvent in events)
            {
                onEvent.SInvoke(args);
            }
        }
    }
}