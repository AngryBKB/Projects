using Cysharp.Threading.Tasks;

namespace Framework.Core
{
    public sealed class SceneManager : Manager<SceneManager>
    {
        public bool isLoading { get; private set; }

        public Scene current { get; private set; }

        private SceneManager()
        {
        }

        public override void Start()
        {
            base.Start();
            isLoading = false;
        }

        public async UniTask LoadScene(Scene scene)
        {
            if (isLoading)
            {
                return;
            }

            isLoading = true;
            if (current != null)
            {
                await current.Leave();
            }

            await Assets.UnloadUnusedAssets();

            current = scene;
            await current.Enter();
            isLoading = false;
        }

        public override void Dispose()
        {
            if (current != null)
            {
                current.Dispose();
                current = null;
            }

            isLoading = false;
            base.Dispose();
        }

        public override void Update()
        {
            if (!isLoading)
            {
                current?.Update();
            }
        }
    }
}