using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.ActionLists
{
    public class ActionTList<T> : IEnumerable<Action<T>>
    {
        private readonly List<Action<T>> actions = new List<Action<T>>();
        private int depth;
        private bool dirty;

        public IReadOnlyList<Action<T>> Actions
        {
            get
            {
                return actions;
            }
        }

        public void Add(Action<T> action)
        {
            if (action == null)
            {
                return;
            }

            if (!actions.Contains(action))
            {
                actions.Add(action);
            }
        }

        public void Remove(Action<T> action)
        {
            if (action == null)
            {
                return;
            }

            if (depth > 0)
            {
                for (var i = 0; i < actions.Count; i++)
                {
                    if (actions[i] == action)
                    {
                        actions[i] = null;
                        dirty = true;
                    }
                }
            }
            else
            {
                actions.Remove(action);
            }
        }

        public void Invoke(T t)
        {
            try
            {
                depth += 1;

                var count = actions.Count;
                for (var i = 0; i < count; i++)
                {
                    try
                    {
                        if (i >= actions.Count)
                        {
                            break;
                        }

                        var action = actions[i];
                        if (action == null)
                        {
                            continue;
                        }

                        action.Invoke(t);
                    }
                    catch (Exception e)
                    {
                        Log.Exception(e);
                    }
                }
            }
            finally
            {
                depth -= 1;
                if (depth == 0 && dirty)
                {
                    Compact();
                }
            }
        }

        private void Compact()
        {
            var writeCount = 0;
            var count = actions.Count;
            for (var i = 0; i < count; i++)
            {
                var action = actions[i];
                if (action != null)
                {
                    if (i != writeCount)
                    {
                        actions[writeCount] = action;
                    }

                    writeCount += 1;
                }
            }

            if (writeCount < count)
            {
                actions.RemoveRange(writeCount, count - writeCount);
            }

            dirty = false;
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
