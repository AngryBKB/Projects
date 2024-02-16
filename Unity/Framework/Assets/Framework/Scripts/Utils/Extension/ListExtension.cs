using System.Collections.Generic;

namespace Framework.Extension
{
    public static class ListExtension
    {
        public static void RemoveAtSwap<T>(this List<T> list, int index)
        {
            var last = list.Count - 1;
            (list[index], list[last]) = (list[last], list[index]);
            list.RemoveAt(last);
        }
    }
}