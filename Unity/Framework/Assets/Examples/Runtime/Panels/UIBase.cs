using Framework.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Examples
{
    public abstract class UIBase : UI
    {
        [SerializeField]
        protected UnityEvent<int> onSortingOrderChangedEvent;

        public override void SetSortingOrder(int sortingOrder)
        {
            base.SetSortingOrder(sortingOrder);
            if (onSortingOrderChangedEvent != null)
            {
                onSortingOrderChangedEvent.Invoke(sortingOrder);
            }
        }
    }
}