using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XConfirmAsync : MonoBehaviour
    {
        protected Button cancelBtn;
        protected Button sureBtn;
        protected Text tipTxt;

        protected XConfirmOperation operation;
        
        protected virtual void Awake()
        {
            cancelBtn = transform.Find("cancelBtn").GetComponent<Button>();
            sureBtn = transform.Find("sureBtn").GetComponent<Button>();
            tipTxt = transform.Find("text").GetComponent<Text>();
        }

        public void ShowTip(string tip, Callback<XConfirmState> callback, bool showCancel = true)
        {
            if (callback == null)
            {
                return;
            }
            
            gameObject.SetActive(true);
            tipTxt.text = tip;

            sureBtn.AddListener(() =>
            {
                callback.Invoke(XConfirmState.Confirm);
                gameObject.SetActive(false);
            }, true);

            if (showCancel)
            {
                cancelBtn.gameObject.SetActive(true);
                cancelBtn.AddListener(() =>
                {
                    callback.Invoke(XConfirmState.Cancel);
                    gameObject.SetActive(false);
                }, true);
            }
            else
            {
                cancelBtn.gameObject.SetActive(false);
            }
        }

        public XConfirmOperation ShowTipAsync(string tip, bool showCancel = true)
        {
            if (operation != null)
            {
                operation.state = XConfirmState.Cancel;
            }

            gameObject.SetActive(true);
            cancelBtn.gameObject.SetActive(showCancel);
            tipTxt.text = tip;
            operation = new XConfirmOperation();
            sureBtn.AddListener(() =>
            {
                operation?.SetState(XConfirmState.Confirm);
                gameObject.SetActive(false);
            }, true);
            
            if (showCancel)
            {
                cancelBtn.gameObject.SetActive(true);
                cancelBtn.AddListener(() =>
                {
                    operation?.SetState(XConfirmState.Cancel);
                    gameObject.SetActive(false);
                }, true);
            }
            else
            {
                cancelBtn.gameObject.SetActive(false);
            }

            return operation;
        }

        private void OnDestroy()
        {
            if (operation != null && !operation.isDone)
            {
                operation.SetState(XConfirmState.Cancel);
                operation = null;
            }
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