using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Framework.Core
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
                values[0] = values[--count];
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
            while (i < count / 2)
            {
                var left = values[i * 2 + 1];
                var right = values[i * 2 + 2];
                if (compare(t, left) && compare(t, right))
                {
                    break;
                }

                if (compare(left, right))
                {
                    values[i] = left;
                    i = i * 2 + 1;
                }
                else
                {
                    values[i] = right;
                    i = i * 2 + 2;
                }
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
                p = (p - 1) / 2;
            }

            values[i] = t;
        }

        public void Clear()
        {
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

            CapacityExpansion(capacity * 2);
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
                throw new ArgumentOutOfRangeException("The capacity cannot be less than the current count");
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
