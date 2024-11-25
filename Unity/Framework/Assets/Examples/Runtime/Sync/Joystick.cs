using UnityEngine;
using UnityEngine.EventSystems;

namespace Examples
{
    public class Joystick : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        [SerializeField]
        private Camera cachedCamera;

        [SerializeField]
        private Transform dot;

        [SerializeField, Min(0)]
        private float maxLength = 50;

        private RectTransform parent;
        private RectTransform cachedTransform;
        private Vector2 defaultPosition;
        private Vector2 input;
        private bool isPress;

        private void Awake()
        {
            cachedTransform = (RectTransform) transform;
            parent = (RectTransform) cachedTransform.parent;
            defaultPosition = cachedTransform.localPosition;
        }

        public Vector2 GetInput()
        {
            return input;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            isPress = true;
            var screenPosition = eventData.position;
            UpdateInput(screenPosition);
            
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPosition, cachedCamera, out var position))
            {
                cachedTransform.localPosition = position;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isPress = false;
            UpdateInput(eventData.position);
            cachedTransform.localPosition = defaultPosition;
        }

        public void OnDrag(PointerEventData eventData)
        {
            UpdateInput(eventData.position);
        }

        private void UpdateInput(Vector2 screenPosition)
        {
            if (isPress)
            {
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(cachedTransform, screenPosition, cachedCamera, out var position))
                {
                    position = Vector3.ClampMagnitude(position, maxLength);
                    dot.localPosition = position;
                    input = position / maxLength;
                }
                else
                {
                    input = Vector2.zero;
                    dot.localPosition = Vector3.zero;
                }
            }
            else
            {
                input = Vector2.zero;
                dot.localPosition = Vector3.zero;
            }
        }

        public void SetCamera(Camera cam)
        {
            cachedCamera = cam;
        }
    }
}