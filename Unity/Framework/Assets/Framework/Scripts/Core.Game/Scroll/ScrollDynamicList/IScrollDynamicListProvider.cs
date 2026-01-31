using UnityEngine;

namespace Framework.Core.Game
{
    public interface IScrollDynamicListProvider {
        void OnItemUpdate(int index, Transform tran);
        float GetItemSize(int index, Transform tran);
    }
}