using System.Collections.Generic;

namespace Framework.Pool
{
    public class DictionaryPool<TKey, TValue> : CollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>
    {

    }
}