using System.Collections.Generic;

namespace Framework.Entity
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
            }
            else
            {
                list = new List<T>(capacity);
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