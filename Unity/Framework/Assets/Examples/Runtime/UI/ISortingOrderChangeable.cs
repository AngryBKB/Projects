using UnityEngine.Events;

namespace Examples
{
    public interface ISortingOrderChangeable
    {
        UnityEvent<int> GetSortingOrderChangedEvent();
    }
}