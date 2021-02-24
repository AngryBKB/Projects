using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal sealed class ResourceManager : Manager<ResourceManager> {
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

        public override void Update() {
            loader.Update();
        }

        internal Asset LoadAsset(string path) {
            return loader.LoadAsset(path);
        }

        internal Asset LoadAssetAsync(string path) {
            return loader.LoadAssetAsync(path);
        }

        // public T[] LoadWithSubAssets<T>(string path) where T : Object {
        //     return loader.LoadWithSubAssets<T>(path);
        // }
        //
        // public void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) where T : Object {
        //     loader.LoadWithSubAssetsAsync<T>(path, onLoadedWithSubAssets);
        // }

//         public void UnloadAsset(Object obj) {
// #if UNITY_EDITOR
//             if (loader == null) {
//                 return;
//             }
// #endif
//             loader.UnloadAsset(obj);
//         }

        // public void UnloadAssets<T>(T[] objs) where T : Object {
        //     loader.UnloadAssets(objs);
        // }

        internal AsyncOperation UnloadUnusedAssets() {
            return loader.UnloadUnusedAssets();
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

    public static class Assets {
        public static Asset Load(string path) {
            return ResourceManager.Instance.LoadAsset(path);
        }
        
        public static Asset LoadAsync(string path) {
            return ResourceManager.Instance.LoadAssetAsync(path);
        }

        public static async UniTask<Asset> LoadTask(string path) {
            var asset = ResourceManager.Instance.LoadAssetAsync(path);
            await asset;
            return asset;
        }

        public static AsyncOperation UnloadUnusedAssets() {
            return ResourceManager.Instance.UnloadUnusedAssets();
        }

#if UNITY_EDITOR
        public new static string ToString() {
            return ResourceManager.Instance.ToString();
        }
#endif
    }
}