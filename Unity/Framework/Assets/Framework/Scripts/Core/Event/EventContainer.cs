using System;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;

namespace Framework.Core
{
    internal class EventContainer
    {
        private readonly List<EventDelegate> events = new List<EventDelegate>();

        public bool Add(EventDelegate onEvent)
        {
            if (onEvent == null || events.Contains(onEvent))
            {
                return false;
            }

            events.Add(onEvent);
            return true;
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

        public void Action(object[] args)
        {
            var count = events.Count;
            if (count == 0)
            {
                return;
            }

            if (count == 1)
            {
                Invoke(events[0], args);
                return;
            }

            var snapshot = ListPool<EventDelegate>.Get();
            try
            {
                snapshot.AddRange(events);
                for (var i = 0; i < snapshot.Count; i++)
                {
                    Invoke(snapshot[i], args);
                }
            }
            finally
            {
                ListPool<EventDelegate>.Release(snapshot);
            }
        }

        private static void Invoke(EventDelegate onEvent, object[] args)
        {
            try
            {
                onEvent.Invoke(args);
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }
        }
    }
}

