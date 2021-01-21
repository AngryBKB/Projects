using Object = UnityEngine.Object;

namespace Framework.Core {
    public sealed class ResourceManager : Manager<ResourceManager> {
        private AssetLoader loader;

        private ResourceManager() {
            
        }
        
        public override void Awake() {
#if UNITY_EDITOR
            loader = Game.Instance.useAssetBundle ? (AssetLoader) new AssetBundleLoader() : new UnityResourcesLoader();
#else
            loader = new AssetBundleLoader();
#endif
            loader.Init();
        }

        public override void Update(float dt) {
            loader.Update();
        }

        public T LoadAsset<T>(string path, string subAssetName = "") where T : Object {
            return loader.LoadAsset<T>(path, subAssetName);
        }

        public void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset, string subAssetName = "") where T : Object {
            loader.LoadAssetAsync<T>(path, onLoadedAsset, subAssetName);
        }

        public T[] LoadWithSubAssets<T>(string path) where T : Object {
            return loader.LoadWithSubAssets<T>(path);
        }

        public void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) where T : Object {
            loader.LoadWithSubAssetsAsync<T>(path, onLoadedWithSubAssets);
        }

        public void UnloadAsset(Object obj) {
#if UNITY_EDITOR
            if (loader == null) {
                return;
            }
#endif
            loader.UnloadAsset(obj);
        }

        public void UnloadAssets<T>(T[] objs) where T : Object {
            loader.UnloadAssets(objs);
        }

        public void UnloadUnusedAssets() {
            loader.UnloadUnusedAssets();
        }

        public override void Dispose() {
            loader.Dispose();
            base.Dispose();
        }
        
#if UNITY_EDITOR
        public override string ToString() {
            return loader.ToString();
        }
#endif
    }
}