using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using Framework.Core.Game;

namespace Examples
{
    public abstract class UIBase : UI, ISortingOrderChangeable
    {
        [SerializeField]
        protected UnityEvent<int> sortingOrderChangedEvent;

        public virtual async UniTask OnInitAsync()
        {
            await UniTask.CompletedTask;
        }
        
        protected override void OnSortingOrderChange(int sortingOrder)
        {
            if (sortingOrderChangedEvent != null)
            {
                sortingOrderChangedEvent.Invoke(sortingOrder);
            }
        }

        public void RegisterEvent(UnityAction<int> callback)
        {
            sortingOrderChangedEvent.AddListener(callback);
        }

        public void UnregisterEvent(UnityAction<int> callback)
        {
            sortingOrderChangedEvent.RemoveListener(callback);
        }
    }
}