using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Framework.Core
{
    internal sealed class ResourceManager : Manager<ResourceManager>
    {
        private AssetLoader loader;

        private ResourceManager()
        {
        }

        public override void Awake()
        {
#if UNITY_EDITOR
            loader = Game.Instance.useAssetBundle ? (AssetLoader) new AssetBundleLoader() : new UnityResourcesLoader();
#else
            loader = new AssetBundleLoader();
#endif
            loader.Init();
        }

        public override void Update()
        {
            loader.Update();
        }

        public Asset LoadAsset(string path, bool async)
        {
            return loader.LoadAsset(path, async);
        }

        public Asset LoadScene(string path)
        {
            return loader.LoadScene(path);
        }

        public AsyncOperation UnloadUnusedAssets()
        {
            return loader.UnloadUnusedAssets();
        }

        public override void Dispose()
        {
            loader.Dispose();
            loader = null;
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return loader.ToString();
        }
#endif
    }

    public static class Assets
    {
        public static Asset LoadAsset(string path, bool async = true)
        {
            return ResourceManager.Instance.LoadAsset(path, async);
        }

        public static async UniTask<Asset> LoadAssetTask(string path)
        {
            var asset = ResourceManager.Instance.LoadAsset(path, true);
            await asset;
            return asset;
        }

        public static Asset LoadScene(string path)
        {
            return ResourceManager.Instance.LoadScene(path);
        }

        public static async UniTask<Asset> LoadSceneTask(string path)
        {
            var asset = ResourceManager.Instance.LoadScene(path);
            await asset;
            return asset;
        }

        public static AsyncOperation UnloadUnusedAssets()
        {
            return ResourceManager.Instance.UnloadUnusedAssets();
        }

#if UNITY_EDITOR
        public new static string ToString()
        {
            return ResourceManager.Instance.ToString();
        }
#endif
    }
}