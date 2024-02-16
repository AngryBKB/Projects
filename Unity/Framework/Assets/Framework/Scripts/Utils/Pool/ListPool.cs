using System.Collections.Generic;

namespace Framework.Pool
{
    public static class ListPool<T>
    {
        private static readonly List<List<T>> lists = new List<List<T>>(32);

        public static List<T> Get(int capacity = 32)
        {
            List<T> list;
            var count = lists.Count;
            if (count > 0)
            {
                var last = count - 1;
                list = lists[last];
                lists.RemoveAt(last);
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
            var list = Get();
            if (source != null)
            {
                list.AddRange(source);
            }

            return list;
        }
        
        public static List<T> Get(List<T> source)
        {
            List<T> list;
            if (source != null)
            {
                list = Get(source.Count);
                list.AddRange(source);
            }
            else
            {
                list = Get();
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

        public static void Precache(int count, int capacity)
        {
            for (var i = 0; i < count; i++)
            {
                var list = new List<T>(capacity);
                lists.Add(list);
            }
        }

        public static void Clear()
        {
            lists.Clear();
        }
    }
}