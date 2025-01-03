using UnityEngine;

namespace Framework.Core.Game
{
    [RequireComponent(typeof(Canvas))]
    [DisallowMultipleComponent]
    public class XCanvasOrderAdder : MonoBehaviour
    {
        [SerializeField]
        private int addOrder = 0;

        private Canvas canvas;

        private Canvas Canvas
        {
            get
            {
                if (canvas == null)
                {
                    canvas = GetComponent<Canvas>();
                }

                return canvas;
            }
        }

        private void Awake()
        {
            Canvas.overrideSorting = true;
        }

        public void SetOrder(int order)
        {
            Canvas.sortingOrder = order + addOrder;
        }

        public void Show()
        {
            Canvas.enabled = true;
        }

        public void Hide()
        {
            Canvas.enabled = false;
        }
    }
}