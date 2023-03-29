using UnityEngine;
using UnityEngine.EventSystems;

namespace Platformer.Example.Moba
{
    public class MoveCameraUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField]
        private Direction6 direction;

        [SerializeField]
        private Space space = Space.World;
        
        private bool isPointEnter;
        
        private void Update()
        {
            if (isPointEnter)
            {
                UIManager.Get().MoveCamera(direction, space);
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