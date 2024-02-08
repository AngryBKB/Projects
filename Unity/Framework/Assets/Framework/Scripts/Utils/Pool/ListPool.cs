using System.Collections.Generic;

namespace Framework.Pool
{
    public static class ListPool<T>
    {
        private static readonly List<List<T>> lists = new List<List<T>>();

        public static List<T> Get(int capacity = 32)
        {
            List<T> list;
            var count = lists.Count;
            if (count > 0)
            {
                list = lists[count - 1];
                lists.RemoveAt(count - 1);
                if (capacity > list.Capacity)
                {
                    list.Capacity = capacity;
                }
            }
            else
            {
                list = new List<T>(capacity);
            }
            
            return list;
        }

        public static List<T> Get(IEnumerable<T> source)
        {
            List<T> list = Get();
            if (source != null)
            {
                list.AddRange(source);
            }

            return list;
        }

        public static void Release(List<T> list)
        {
            if (list == null)
            {
                return;
            }
            
            list.Clear();
            lists.Add(list);
        }

        public static void Clear()
        {
            lists.Clear();
        }
    }
}