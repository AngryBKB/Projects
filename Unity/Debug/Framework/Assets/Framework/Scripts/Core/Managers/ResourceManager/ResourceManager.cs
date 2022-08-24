using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Framework.Core
{
    public sealed class ResourceManager : Manager
    {
        private AssetLoader loader;

        public override void Awake()
        {
#if UNITY_EDITOR
            loader = Game.Instance.useAssetBundle ? new AssetBundleLoader() : new AssetDatabaseLoader();
#else
            loader = new AssetBundleLoader();
#endif
            loader.Init();
        }

        public override void Update()
        {
            loader.Update();
        }

        public Asset LoadAsset(string path, bool async = true)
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
            return GameEntry.resource.LoadAsset(path, async);
        }

        public static async UniTask<Asset> LoadAssetTask(string path)
        {
            var asset = GameEntry.resource.LoadAsset(path, true);
            await asset;
            return asset;
        }

        public static Asset LoadScene(string path)
        {
            return GameEntry.resource.LoadScene(path);
        }

        public static async UniTask<Asset> LoadSceneTask(string path)
        {
            var asset = GameEntry.resource.LoadScene(path);
            await asset;
            return asset;
        }

        public static AsyncOperation UnloadUnusedAssets()
        {
            return GameEntry.resource.UnloadUnusedAssets();
        }

#if UNITY_EDITOR
        public new static string ToString()
        {
            return GameEntry.resource.ToString();
        }
#endif
    }
}