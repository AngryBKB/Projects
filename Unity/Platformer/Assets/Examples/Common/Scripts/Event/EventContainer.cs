using System.Collections.Generic;

namespace Platformer.Example
{
    internal class EventContainer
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

        public void TryAction(params object[] args)
        {
            foreach (var onEvent in events)
            {
                onEvent.Invoke(args);
            }
        }
    }
}