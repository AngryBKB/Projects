using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Framework.Core.Game
{
    public class Heap<T> : IEnumerable<T>
    {
        private T[] values;

        private int count;

        private int capacity;

        private Func<T, T, bool> compare;

        public Heap(int capacity = 8)
        {
            count = 0;
            values = new T[capacity];
            this.capacity = capacity;
        }

        public Heap(Func<T, T, bool> compare, int capacity = 8) : this(capacity)
        {
            this.compare = compare;
        }

        public void Push(T t)
        {
            if (compare == null)
            {
                throw new Exception("compare function is not set!");
            }
            
            CheckRange();
            values[count++] = t;
            Up();
        }

        public T Pop()
        {
            if (compare == null)
            {
                throw new Exception("compare function is not set!");
            }
            
            if (count > 0)
            {
                var t = values[0];
                var lastIndex = count - 1;
                values[0] = values[lastIndex];
                values[lastIndex] = default;
                count = lastIndex;
                Down();

                return t;
            }

            return default;
        }

        public T Top()
        {
            return count > 0 ? values[0] : default;
        }

        private void Down()
        {
            if (count <= 1)
            {
                return;
            }

            var t = values[0];
            var i = 0;
            var j = 1;
            var end = count - 1;
            while (j <= end)
            {
                var value = values[j];

                var j1 = j + 1;
                if (j1 <= end && !compare(value, values[j1]))
                {
                    j = j1;
                    value = values[j];
                }
                
                if (compare(t, value))
                {
                    break;
                }

                values[i] = value;
                i = j;
                j = i * 2 + 1;
            }

            values[i] = t;
        }

        private void Up()
        {
            if (count <= 1)
            {
                return;
            }

            var i = count - 1;
            var t = values[i];
            var p = (i - 1) / 2;
            while (i > 0)
            {
                var u = values[p];
                if (compare(u, t))
                {
                    break;
                }

                values[i] = u;
                i = p;
                p = (i - 1) / 2;
            }

            values[i] = t;
        }

        public void Clear()
        {
            Array.Clear(values, 0, count);
            count = 0;
        }
        
        public bool IsValidIndex(int index)
        {
            return index >= 0 && index < count;
        }

        private void CheckRange()
        {
            if (count < capacity)
            {
                return;
            }

            var newCapacity = Math.Max(4, capacity * 2);
            CapacityExpansion(newCapacity);
        }
        
        private void CapacityExpansion(int newCapacity)
        {
            capacity = newCapacity;
            var temp = values;
            values = new T[capacity];
            Array.Copy(temp, values, count);
        }
        
        public int GetCount()
        {
            return count;
        }

        public bool IsEmpty()
        {
            return count == 0;
        }
        
        public int GetCapacity()
        {
            return capacity;
        }
        
        public void SetCapacity(int newCapacity)
        {
            if (newCapacity < count)
            {
                throw new ArgumentOutOfRangeException();
            }

            if (newCapacity > count)
            {
                CapacityExpansion(newCapacity);
            }
        }

        public Func<T, T, bool> GetCompare()
        {
            return compare;
        }

        public void SetCompare(Func<T, T, bool> newCompare)
        {
            compare = newCompare;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            for (var i = 0; i < count; i++)
            {
                builder.Append(values[i]);
            }

            return builder.ToString();
        }

        public struct Enumerator : IEnumerator<T>
        {
            private Heap<T> heap;
            private int index;

            public Enumerator(Heap<T> heap)
            {
                this.heap = heap;
                index = 0;
                Current = default;
            }

            public bool MoveNext()
            {
                if (index < heap.count)
                {
                    Current = heap.values[index++];
                    return true;
                }

                Current = default;
                return false;
            }

            public void Reset()
            {
                index = 0;
                Current = default;
            }

            public T Current { get; private set; }

            object IEnumerator.Current { get { return Current; } }

            public void Dispose()
            {
                heap = null;
            }
        }
    }
}
