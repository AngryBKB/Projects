using System.Collections.Generic;

namespace Framework.Pool
{
    public sealed class ListPool<T> : CollectionPool<List<T>, T>
    {
        private ListPool()
        {
            
        }
    }
}