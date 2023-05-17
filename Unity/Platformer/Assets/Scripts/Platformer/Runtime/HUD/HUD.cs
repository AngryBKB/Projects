using UnityEngine;
using UnityEngine.UI;

namespace Platformer
{
    public class HUD : GameBehaviour
    {
        [SerializeField]
        protected Canvas canvas;

        [SerializeField]
        protected Camera uiCamera;

        protected virtual void Awake()
        {
            
        }

        protected virtual void Start()
        {
            
        }

        public virtual void Show()
        {
            if (gameObject.activeSelf)
            {
                return;
            }
            
            gameObject.SetActive(true);
        }

        public virtual void Hide()
        {
            if (!gameObject.activeSelf)
            {
                return;
            }
            
            gameObject.SetActive(false);
        }
    }
}