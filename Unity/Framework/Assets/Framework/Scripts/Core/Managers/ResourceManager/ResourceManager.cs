using UnityEngine;

namespace Framework.Core
{
    public sealed class ResourceManager : Manager
    {
        private AssetLoader loader;

        public override void Awake()
        {
            base.Awake();
#if UNITY_EDITOR
            loader = Game.Instance.useAssetBundle ? (AssetLoader)new AssetBundleLoader() : new AssetDatabaseLoader();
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
}