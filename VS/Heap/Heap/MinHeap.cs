using System;
using System.Collections.Generic;

public class MinHeap<TValue, TKey> : Heap<TValue> where TKey : IComparable<TKey> {
    public MinHeap(Func<TValue, TKey> keySelector, int capacity = 8) : base(capacity) {
        compare = (value1, value2) => {
            TKey key1 = keySelector(value1);
            TKey key2 = keySelector(value2);

            return key1.CompareTo(key2) == -1;
        };
    }
}