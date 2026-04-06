using Cysharp.Threading.Tasks;
using Framework.Core.Game;
using Framework.Pool;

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
    }
}