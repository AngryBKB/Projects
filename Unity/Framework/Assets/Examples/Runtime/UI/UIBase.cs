using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using Framework.Core.Game;

namespace Examples
{
    public abstract class UIBase : UI, ISortingOrderChangeable
    {
        [SerializeField]
        protected UnityEvent<int> onSortingOrderChangedEvent;

        public virtual async UniTask OnInitAsync()
        {
            await UniTask.CompletedTask;
        }
        
        public override void SetSortingOrder(int sortingOrder)
        {
            base.SetSortingOrder(sortingOrder);
            if (onSortingOrderChangedEvent != null)
            {
                onSortingOrderChangedEvent.Invoke(sortingOrder);
            }
        }

        public UnityEvent<int> GetSortingOrderChangedEvent()
        {
            return onSortingOrderChangedEvent;
        }
    }
}