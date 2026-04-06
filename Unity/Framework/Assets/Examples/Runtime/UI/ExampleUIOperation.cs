using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.Core.Game;
using Framework.Pool;
using UnityEngine;

namespace Examples
{
    public class ExampleUIOperation : UIOperation
    {
        public ExampleUIOperation(UIConfig config) : base(config)
        {
        }

        protected override async void Start()
        {
            var assetTask = LoadAssetTask();
            var netTask = RequireNet();

            var tasks = ListPool<UniTask>.Get();
            tasks.Add(assetTask);
            tasks.Add(netTask);
            
            await UniTask.WhenAll(tasks);

            ListPool<UniTask>.Release(tasks);

            Instantiate();
            await InitUITask();
            Complete();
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
            if (isError)
            {
                return;
            }

            var canvasGroup = ui.gameObject.RequireComponent<CanvasGroup>();
            canvasGroup.alpha = 0;
            
            InvokeUIInit();

            var uiBase = (UIBase)ui;
            await uiBase.OnInitAsync();
            
            InvokeUIShow();
            
            canvasGroup.alpha = 1;
        }
    }
}