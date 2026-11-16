using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;

namespace Framework.ActionLists
{
    public abstract class TombstoneList<T> : IEnumerable<T>
    {
        private readonly List<T> items = new List<T>();
        private readonly Dictionary<T, int> itemIndices = new Dictionary<T, int>();
        private int depth;
        private int tombstone;
        private const int CompactLimit = 5;

        public void Add(T item)
        {
            if (item == null || itemIndices.ContainsKey(item))
            {
                return;
            }

            itemIndices.Add(item, items.Count);
            items.Add(item);
        }

        public void Remove(T t)
        {
            if (t == null)
            {
                return;
            }

            if (itemIndices.Remove(t, out var index))
            {
                if (depth > 0)
                {
                    tombstone += 1;
                }
                else
                {
                    var last = items.Count - 1;
                    if (index == last)
                    {
                        items.RemoveAt(last);
                    }
                    else
                    {
                        tombstone += 1;
                        if (tombstone >= CompactLimit)
                        {
                            Compact();
                        }
                    }
                }
            }
        }

        public void Foreach(Action<T> action)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }
            
            Foreach(static (item, self) => self(item), action);
        }

        public void Foreach<TArg>(Action<T, TArg> action, TArg arg)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }
            
            try
            {
                depth += 1;

                var count = items.Count;
                for (var i = 0; i < count; i++)
                {
                    try
                    {
                        if (i >= items.Count)
                        {
                            break;
                        }
                        
                        var item = items[i];
                        if (!itemIndices.TryGetValue(item, out var index) || index != i)
                        {
                            continue;
                        }

                        action(item, arg);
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
                if (depth == 0 && tombstone > 0)
                {
                    Compact();
                }
            }
        }
        
        private void Compact()
        {
            var writeCount = 0;
            for (var i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (itemIndices.TryGetValue(item, out var index) && index == i)
                {
                    items[writeCount] = item;
                    itemIndices[item] = writeCount;
                    writeCount++;
                }
            }

            if (writeCount < items.Count)
            {
                items.RemoveRange(writeCount, items.Count - writeCount);
            }

            tombstone = 0;
        }
        
        public virtual void Clear()
        {
            items.Clear();
            itemIndices.Clear();
            tombstone = 0;
        }
        
        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator<T> IEnumerable<T>.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public struct Enumerator : IEnumerator<T>
        {
            private readonly TombstoneList<T> owner;
            private int index;
            private T current;

            public Enumerator(TombstoneList<T> owner)
            {
                this.owner = owner;
                index = -1;
                current = default;
            }
            
            public bool MoveNext()
            {
                while (++index < owner.items.Count)
                {
                    var item = owner.items[index];
                    if (owner.itemIndices.TryGetValue(item, out var idx) && idx == index)
                    {
                        current = item;
                        return true;
                    }
                }
                
                current = default;
                return false;
            }

            public void Reset()
            {
                index = -1;
                current = default;
            }

            public T Current => current;

            object IEnumerator.Current => Current;

            public void Dispose()
            {
                
            }
        }
    }
}