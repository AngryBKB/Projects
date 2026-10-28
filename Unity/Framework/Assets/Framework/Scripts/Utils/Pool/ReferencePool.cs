using System.Collections.Generic;

namespace Framework.Pool
{
    public static class ReferencePool<T> where T : new()
    {
        private static readonly List<T> references = new List<T>(32);

        public static T Get()
        {
            T t;
            
            var count = references.Count;
            if (count > 0)
            {
                var last = count - 1;
                t = references[last];

                references.RemoveAt(last);
            }
            else
            {
                t = new T();
            }
            
            return t;
        }

        public static void Release(T t)
        {
            if (t == null)
            {
                return;
            }
            
            if (t is IResettable disposable)
            {
                disposable.Reset();
            }

            if (references.Count < 1024)
            {
                references.Add(t);
            }
        }

        public static void Precache(int count)
        {
            for (var i = 0; i < count; i++)
            {
                var t = new T();
                references.Add(t);
            }
        }

        public static void Clear()
        {
            references.Clear();
        }
    }
}