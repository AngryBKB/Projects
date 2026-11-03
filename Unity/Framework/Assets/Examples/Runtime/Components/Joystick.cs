using UnityEngine;
using UnityEngine.EventSystems;

namespace Examples
{
    public class Joystick : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        [SerializeField]
        private Camera targetCamera;
        
        [SerializeField]
        private AxisOptions axisOptions = AxisOptions.Both;

        [SerializeField]
        private bool isFixed = true;

        [SerializeField]
        private Transform handle;
        
        [SerializeField, Range(0, 1)]
        private float deadZone;

        [SerializeField, Min(0)]
        private float range = 50;

        private RectTransform parent;
        private RectTransform cachedTransform;
        private Vector2 defaultPosition;
        private Vector2 input;
        private bool isPress;

        [System.Flags]
        public enum AxisOptions
        {
            Horizontal = 1 << 1,
            Vertical = 1 << 2,
            Both = Horizontal | Vertical,
        }

        private void Awake()
        {
            cachedTransform = (RectTransform) transform;
            parent = (RectTransform) cachedTransform.parent;
            defaultPosition = cachedTransform.anchoredPosition;
        }

        public Camera GetTargetCamera()
        {
            if (targetCamera == null)
            {
                var canvas = GetComponentInParent<Canvas>();
                if (canvas != null)
                {
                    canvas = canvas.rootCanvas;
                    targetCamera = canvas.worldCamera;
                }
            }

            return targetCamera;
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            isPress = true;
            var screenPosition = eventData.position;
            UpdateInput(screenPosition);
            
            if (!isFixed && RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPosition, GetTargetCamera(), out var position))
            {
                cachedTransform.anchoredPosition = position;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isPress = false;
            UpdateInput(eventData.position);
            cachedTransform.anchoredPosition = defaultPosition;
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateInput(eventData.position);
        }

        private void UpdateInput(Vector2 screenPosition)
        {
            var position = Vector2.zero;
            if (isPress && RectTransformUtility.ScreenPointToLocalPointInRectangle(cachedTransform, screenPosition, GetTargetCamera(), out position))
            {
                position = Vector3.ClampMagnitude(position, range);
                if ((axisOptions & AxisOptions.Horizontal) == 0)
                {
                    position.x = 0;
                }

                if ((axisOptions & AxisOptions.Vertical) == 0)
                {
                    position.y = 0;
                }

                if (position.magnitude < deadZone * range)
                {
                    position = Vector2.zero;
                }
            }

            handle.localPosition = position;
            input = position / range;
        }

        public Vector2 GetInput()
        {
            return input;
        }

        public float GetHorizontal()
        {
            return input.x;
        }

        public float GetVertical()
        {
            return input.y;
        }

        public void SetTargetCamera(Camera cam)
        {
            targetCamera = cam;
        }
    }
}