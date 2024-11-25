using System;
using System.Collections;
using System.Collections.Generic;

public class CircleList<T> : IEnumerable<T>
{
    private int size;
    private int start;
    private int end;
    private T[] array;

    public int Count
    {
        get
        {
            return size;
        }
    }
    
    public CircleList() : this(0)
    {
        
    }

    public CircleList(int capacity)
    {
        if (capacity > 0)
        {
            array = new T[capacity];
        }
        else
        {
            array = Array.Empty<T>();
        }

        start = 0;
        end = 0;
    }

    public T this[int index]
    {
        get
        {
            var temp = GetIndex(index);
            return array[temp];
        }
        set
        {
            var temp = GetIndex(index);
            array[temp] = value;
        }
    }

    private int GetIndex(int index)
    {
        if (index < 0 || size == 0 || index >= size)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        var temp = (index + start) % array.Length;
        if (start < end && (temp < start || temp >= end) || (temp >= end && temp < start))
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return temp;
    }

    public void AddFirst(T t)
    {
        if (size == array.Length)
        {
            Expand();
        }

        start -= 1;
        if (start < 0) {
            start = array.Length - 1;
        }
        
        array[start] = t;
        size += 1;
    }

    public void AddLast(T t)
    {
        if (size == array.Length)
        {
            Expand();
        }

        array[end] = t;
        end = (end + 1) % array.Length;
        size += 1;
    }

    public void RemoveFirst()
    {
        if (size == 0)
        {
            return;
        }

        start = (start + 1) % array.Length;
        size -= 1;
    }

    public void RemoveLast()
    {
        if (size == 0)
        {
            return;
        }

        end -= 1;
        if (end < 0) {
            end = array.Length - 1;
        }
        
        size -= 1;
    }

    private void Expand()
    {
        var capacity = array.Length * 2;
        if (capacity < 4)
        {
            capacity = 4;
        }

        var oldArray = array;
        array = new T[capacity];

        if (start < end)
        {
            Array.Copy(oldArray, start, array, 0, size);
        }
        else
        {
            Array.Copy(oldArray, start, array, 0, oldArray.Length - start);
            Array.Copy(oldArray, 0, array, oldArray.Length - start, end);
        }

        start = 0;
        end = size % capacity;
    }

    public void Clear()
    {
        if (start < end)
        {
            Array.Clear(array, start, size);
        }
        else
        {
            Array.Clear(array, start, array.Length - start);
            Array.Clear(array, 0, start);
        }

        size = 0;
        start = 0;
        end = 0;
    }

    public IEnumerator<T> GetEnumerator()
    {
        return new Enumerator(this);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private struct Enumerator : IEnumerator<T>
    {
        private readonly CircleList<T> list;
        private int count;
        private int index;

        public Enumerator(CircleList<T> list)
        {
            this.list = list;
            count = 0;
            index = list.start - 1;
        }

        public bool MoveNext()
        {
            if (list.size == 0 || count >= list.size)
            {
                return false;
            }

            index = (index + 1) % list.array.Length;
            if (list.start < list.end && (index < list.start || index >= list.end) || index < list.start && index >= list.end)
            {
                return false;
            }

            count += 1;
            return true;
        }

        public void Reset()
        {
            count = 0;
            index = list.start - 1;
        }

        public T Current
        {
            get
            {
                return list.array[index];
            }
        }

        object IEnumerator.Current => Current;

        public void Dispose()
        {
            index = list.start - 1;
            count = 0;
        }
    }
}