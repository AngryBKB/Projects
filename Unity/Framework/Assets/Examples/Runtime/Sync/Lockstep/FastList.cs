using System.Collections;
using System.Collections.Generic;

namespace Examples.Lockstep
{
    public class FastList<TKey, TValue> : IEnumerable<TValue>
    {
        private readonly List<TValue> values = new List<TValue>();
        private readonly Dictionary<TKey, int> indexMap = new Dictionary<TKey, int>();
        private readonly List<int> freeIndexes = new List<int>();

        public int count
        {
            get
            {
                return indexMap.Count;
            }
        }

        public void Add(TKey key, TValue value)
        {
            if (!indexMap.ContainsKey(key))
            {
                int index;

                var freeCount = freeIndexes.Count;
                if (freeCount > 0) {
                    var last = freeCount - 1;
                    index = freeIndexes[last];
                    freeIndexes.RemoveAt(last);
                    values[index] = value;
                }
                else
                {
                    index = values.Count;
                    values.Add(value);
                }

                indexMap.Add(key, index);
            }
        }

        public void Remove(TKey key)
        {
            if (indexMap.TryGetValue(key, out var index))
            {
                indexMap.Remove(key);
                freeIndexes.Add(index);
            }
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            if (indexMap.TryGetValue(key, out var index))
            {
                value = values[index];
                return true;
            }

            value = default;
            return false;
        }
        
        public IEnumerator<TValue> GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }
        
        public struct Enumerator : IEnumerator<TValue>
        {
            private readonly FastList<TKey, TValue> list;
            private int index;
            private TValue current;
        
            internal Enumerator(FastList<TKey, TValue> list)
            {
                this.list = list;
                index = 0;
                current = default;
            }

            public bool MoveNext() {
                var count = list.values.Count;
                for (; index < count; index++) {
                    if (!list.freeIndexes.Contains(index))
                    {
                        current = list.values[index];
                        index += 1;
                        return true;
                    }
                }

                current = default;
                return false;
            }
            
            public TValue Current
            {
                get
                {
                    return current;
                }
            }

            object IEnumerator.Current
            {
                get
                {
                    return Current;
                }
            }
        
            void IEnumerator.Reset()
            {
                index = 0;
                current = default;
            }

            public void Dispose()
            {
            }
        }
    }
}