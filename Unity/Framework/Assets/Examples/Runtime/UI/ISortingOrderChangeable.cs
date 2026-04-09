using UnityEngine.Events;

namespace Examples
{
    public interface ISortingOrderChangeable
    {
        void RegisterEvent(UnityAction<int> callback);
        void UnregisterEvent(UnityAction<int> callback);
    }
}