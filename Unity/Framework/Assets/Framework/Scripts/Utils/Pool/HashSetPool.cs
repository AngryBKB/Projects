using System.Collections.Generic;

namespace Framework.Pool
{
    public sealed class HashSetPool<T> : CollectionPool<HashSet<T>, T>
    {
        private HashSetPool()
        {
            
        }
    }
}