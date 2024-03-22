using System.Collections.Generic;

namespace Framework.Core
{
    internal class EventContainer
    {
        private readonly HashSet<EventDelegate> events = new HashSet<EventDelegate>();

        public bool Add(EventDelegate onEvent)
        {
            return events.Add(onEvent);
        }

        public bool Remove(EventDelegate onEvent)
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

        public void TryAction(params object[] args)
        {
            foreach (var onEvent in events)
            {
                onEvent.TryInvoke(args);
            }
        }
    }
}