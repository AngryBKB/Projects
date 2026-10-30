using Cysharp.Threading.Tasks;
using System;
using Framework.Core;
using Framework.Core.Game;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class ExampleUIOperation : UIOperation
    {
        public ExampleUIOperation(UIConfig config) : base(config)
        {
        }

        protected override void Start()
        {
            OpenAsync().Forget();
        }

        private async UniTaskVoid OpenAsync()
        {
            try
            {
                await UniTask.WhenAll(LoadAssetTask(), RequireNet());

                Instantiate();
                await InitUITask();
            }
            catch (Exception e)
            {
                // 失败也要走 Complete，让 UIGroup 能关闭并释放这次操作；
                // 否则所有 yield return op 的流程会永远等下去。
                isError = true;
                Log.Exception(e);
            }
            finally
            {
                OnLoadComplete();
            }
        }

        protected virtual async UniTask LoadAssetTask()
        {
            LoadAsset();
            await asset;
            CheckAsset();
        }
        
        protected virtual async UniTask RequireNet()
        {
            await UniTask.CompletedTask;
        }

        protected virtual async UniTask InitUITask()
        {
            if (isError || ui == null)
            {
                return;
            }

            var canvasGroup = ui.gameObject.RequireComponent<CanvasGroup>();
            canvasGroup.alpha = 0;
            
            InvokeUIInit();

            if (ui is UIBase uiBase)
            {
                await uiBase.OnInitAsync();
            }
            
            InvokeUIShow();

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1;
            }
        }
    }
}
