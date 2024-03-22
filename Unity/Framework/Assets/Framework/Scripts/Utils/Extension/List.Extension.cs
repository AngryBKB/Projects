using System.Collections.Generic;

namespace Framework.Extension
{
    public static partial class Extensions
    {
        public static void RemoveSwap<T>(this List<T> list, T t)
        {
            var last = list.Count - 1;
            var index = list.IndexOf(t);
            if (index < 0)
            {
                return;
            }
            
            if (index != last)
            {
                (list[index], list[last]) = (list[last], list[index]);
            }
            
            list.RemoveAt(last);
        }
        
        public static void RemoveAtSwap<T>(this List<T> list, int index)
        {
            var last = list.Count - 1;
            if (index != last)
            {
                (list[index], list[last]) = (list[last], list[index]);
            }
            
            list.RemoveAt(last);
        }
    }
}