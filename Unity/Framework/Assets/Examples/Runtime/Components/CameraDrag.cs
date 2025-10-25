using UnityEngine;
using UnityEngine.EventSystems;

namespace Examples
{
    public class CameraDrag : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        [SerializeField]
        private CameraTransformer transformer;

        [SerializeField]
        private float speed = 1;
        
        private bool isDragging;
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            isDragging = true;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            isDragging = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isDragging)
            {
                return;
            }

            var x = eventData.delta.x;
            transformer.transform.Rotate(new Vector3(0, x * speed * Time.deltaTime, 0), Space.World);
        }
    }
}