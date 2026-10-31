using System.Collections.Generic;

namespace Framework.Pool
{
    public sealed class DictionaryPool<TKey, TValue> : CollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>
    {
        private DictionaryPool()
        {
            
        }
    }
}