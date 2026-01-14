using UnityEngine;

namespace Framework.Core.Game
{
    public interface IScrollListProvider
    {
        public void OnItemUpdate(int index, Transform tran);

        public void OnItemRemove(int index, Transform tran)
        {
            
        }

        public void OnUpdateFinish()
        {
            
        }
    }
}