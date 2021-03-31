using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Framework.Core
{
    public class Heap<T> : IEnumerable<T>
    {
        private T[] values;

        public int count { get; private set; }

        public int capacity { get; private set; }

        public bool isEmpty { get { return count == 0; } }

        public Func<T, T, bool> compare { get; protected set; }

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
            CheckRange();
            values[count++] = t;
            Up();
        }

        public T Pop()
        {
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

        public void Down()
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

        public void Up()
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

        private void CheckRange()
        {
            if (count < capacity)
            {
                return;
            }

            capacity *= 2;
            var temp = values;
            values = new T[capacity];
            Array.Copy(temp, values, count);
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
                Reset();
                heap = null;
            }
        }
    }
}
