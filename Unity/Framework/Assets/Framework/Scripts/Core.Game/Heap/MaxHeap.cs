using System;

namespace Framework.Core.Game
{
    public class MaxHeap<TValue, TKey> : Heap<TValue> where TKey : IComparable<TKey>
    {
        public MaxHeap(Func<TValue, TKey> keySelector, int capacity = 8) : base(capacity)
        {
            SetCompare((value1, value2) =>
            {
                var key1 = keySelector(value1);
                var key2 = keySelector(value2);

                return key1.CompareTo(key2) == 1;
            });
        }
    }
}
