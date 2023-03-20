using UnityEngine;
using UnityEngine.EventSystems;

namespace Platformer.Example.Moba
{
    public class MoveCameraUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private Direction4 direction;
        
        private bool isPointEnter;
        
        private void Update()
        {
            if (isPointEnter)
            {
                UIManager.Get().MoveCamera(direction);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isPointEnter = true;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isPointEnter = false;
        }
    }
}