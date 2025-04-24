using System;
using System.Collections.Generic;

namespace Framework.Core.Game
{
    public class SortedList<T>
    {
        private readonly List<T> list;
        private readonly ValueToSortDelegate valueToSort;
        private readonly SortFuncDelegate sortFunc;
        
        public delegate int ValueToSortDelegate(T value);
        public delegate bool SortFuncDelegate(int value1, int value2);

        public int Count
        {
            get
            {
                return list.Count;
            }
        }
        
        public SortedList(ValueToSortDelegate valueToSort, SortFuncDelegate sortFunc) : this(valueToSort, sortFunc, 0)
        {
            
        }

        public SortedList(ValueToSortDelegate valueToSort, SortFuncDelegate sortFunc, int capacity)
        {
            this.valueToSort = valueToSort;
            this.sortFunc = sortFunc;
            list = new List<T>(capacity);
        }
        
        public T this[int index]
        {
            get
            {
                return this.list[index];
            }
        }

        public void Add(T value)
        {
            var sort = valueToSort(value);
            var index = FindInsertIndex(sort);
            list.Insert(index, value);
        }

        public void Remove(T value)
        {
            list.Remove(value);
        }

        public void RemoveAt(int index)
        {
            list.RemoveAt(index);
        }

        public void RemoveAll(Predicate<T> match)
        {
            list.RemoveAll(match);
        }

        public void RemoveRange(int index, int count)
        {
            list.RemoveRange(index, count);
        }

        public void Clear()
        {
            list.Clear();
        }
        
        private int FindInsertIndex(int value)
        {
            var start = 0;
            var end = list.Count - 1;
            while (start <= end)
            {
                var mid = (start + end) / 2;
                var current = valueToSort(list[mid]);
                if (Sort(current, value))
                {
                    start = mid + 1;
                }
                else
                {
                    end = mid - 1;
                }
            }
            
            return start;
        }

        private bool Sort(int value1, int value2)
        {
            if (sortFunc != null)
            {
                return sortFunc(value1, value2);
            }

            return value1 <= value2;
        }
    }
}