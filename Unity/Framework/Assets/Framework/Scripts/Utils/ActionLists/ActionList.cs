using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;

namespace Framework.ActionLists
{
    public class ActionList : IEnumerable<Action>
    {
        private readonly List<Action> actions = new List<Action>();

        public IReadOnlyList<Action> Actions
        {
            get
            {
                return actions;
            }
        }
        
        public void Add(Action action)
        {
            if (action != null)
            {
                actions.Add(action);
            }
        }
        
        public void Remove(Action action)
        {
            if (action != null)
            {
                actions.Remove(action);
            }
        }

        public void Invoke()
        {
            var temps = ListPool<Action>.Get();
            temps.AddRange(actions);
            
            foreach (var action in temps)
            {
                try
                {
                    action?.Invoke();
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }

            ListPool<Action>.Release(temps);
        }

        public void Clear()
        {
            actions.Clear();
        }

        public List<Action>.Enumerator GetEnumerator()
        {
            return actions.GetEnumerator();
        }

        IEnumerator<Action> IEnumerable<Action>.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}