using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XConfirmAsync : MonoBehaviour
    {
        [SerializeField]
        protected Button closeBtn;
        
        [SerializeField]
        protected Button cancelBtn;
        
        [SerializeField]
        protected Button sureBtn;
        
        [SerializeField]
        protected Text contentTxt;

        protected XConfirmOperation confirmOperation;
        protected Callback<XConfirmState> confirmCallback;

        protected virtual void Awake()
        {
            if (cancelBtn != null)
            {
                cancelBtn.AddListener(OnCancel);
            }

            if (closeBtn != null)
            {
                closeBtn.AddListener(OnCancel);
            }

            if (sureBtn != null)
            {
                sureBtn.AddListener(OnConfirm);
            }
        }

        private void OnCancel()
        {
            TryComfirm(XConfirmState.Cancel);
            gameObject.SetActive(false);
        }

        private void OnConfirm()
        {
            TryComfirm(XConfirmState.Confirm);
            gameObject.SetActive(false);
        }

        public void Show(string content, Callback<XConfirmState> callback, bool showCancel = true)
        {
            TryComfirm(XConfirmState.Cancel);
            
            if (callback == null)
            {
                return;
            }

            gameObject.SetActive(true);
            contentTxt.text = content;

            if (cancelBtn != null)
            {
                cancelBtn.gameObject.SetActive(showCancel);
            }
            
            confirmCallback = callback;
        }

        public XConfirmOperation ShowAsync(string content, bool showCancel = true)
        {
            TryComfirm(XConfirmState.Cancel);

            gameObject.SetActive(true);
            contentTxt.text = content;
            
            if (cancelBtn != null)
            {
                cancelBtn.gameObject.SetActive(showCancel);
            }

            confirmOperation = new XConfirmOperation();
            return confirmOperation;
        }

        private void TryComfirm(XConfirmState state)
        {
            if (confirmOperation != null && !confirmOperation.isDone)
            {
                confirmOperation.SetState(state);
                confirmOperation = null;
            }

            if (confirmCallback != null)
            {
                confirmCallback(state);
                confirmCallback = null;
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            TryComfirm(XConfirmState.Cancel);
        }
    }
    
    public enum XConfirmState
    {
        Wait,
        Confirm,
        Cancel,
    }
    
    public class XConfirmOperation : Operation
    {
        public XConfirmState state = XConfirmState.Wait;

        internal void SetState(XConfirmState newState)
        {
            state = newState;
            if (state != XConfirmState.Wait)
            {
                isDone = true;
                InvokeComplete();
            }
        }
    }
}