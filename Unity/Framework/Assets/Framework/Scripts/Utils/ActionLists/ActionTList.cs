using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;

namespace Framework.ActionLists
{
    public class ActionTList<T> : IEnumerable<Action<T>>
    {
        private readonly List<Action<T>> actions = new List<Action<T>>();

        public IReadOnlyList<Action<T>> Actions
        {
            get
            {
                return actions;
            }
        }
        
        public void Add(Action<T> action)
        {
            if (action != null)
            {
                actions.Add(action);
            }
        }
        
        public void Remove(Action<T> action)
        {
            if (action != null)
            {
                actions.Remove(action);
            }
        }

        public void Invoke(T t)
        {
            var temps = ListPool<Action<T>>.Get();
            temps.AddRange(actions);
            
            foreach (var action in temps)
            {
                try
                {
                    action?.Invoke(t);
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }

            ListPool<Action<T>>.Release(temps);
        }

        public void Clear()
        {
            actions.Clear();
        }

        public List<Action<T>>.Enumerator GetEnumerator()
        {
            return actions.GetEnumerator();
        }

        IEnumerator<Action<T>> IEnumerable<Action<T>>.GetEnumerator()
        {
            return GetEnumerator();
        }
        
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}