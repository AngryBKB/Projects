using UnityEngine;

namespace Platformer
{
    public class InteractionUI : MonoBehaviour
    {
        [SerializeField]
        private FloatingUI floatingUIClass;
        
        [SerializeField]
        protected bool autoHideInteraction = true;

        private FloatingUI floatingUI;
        private IInteractor interactor;
        private bool isShowing;
        protected bool isShowingFlag;

        public void Show(IInteractor value)
        {
            isShowingFlag = true;
            if (isShowing && interactor == value)
            {
                return;
            }
 
            isShowing = true;
            interactor = value;
            if (floatingUI == null)
            {
                floatingUI = FloatingUIManger.Get().CreateFloatingUI(floatingUIClass);
            }

            floatingUI.OnShow();

            //GameMode.Get().GetFirstPlayerController().GetCamera().
            floatingUI.SetTaret(transform);
            floatingUI.SetCamera(Camera.main);
        }

        public void Hide()
        {
            floatingUI.OnHide();
            isShowing = false;
            interactor = null;
        }

        public void Remove()
        {
            FloatingUIManger.Get().RemoveFloatingUI(floatingUI);
            isShowing = false;
            interactor = null;
            floatingUI = null;
        }
        
        private void LateUpdate()
        {
            if (isShowing && autoHideInteraction && !isShowingFlag)
            {
                Hide();
            }

            isShowingFlag = false;
        }

        public bool IsShowing()
        {
            return isShowing;
        }
        
        public bool IsShowing(IInteractor value)
        {
            return isShowing && value == interactor;
        }
    }
}