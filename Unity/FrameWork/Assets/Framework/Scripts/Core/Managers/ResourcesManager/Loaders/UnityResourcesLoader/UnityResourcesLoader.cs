using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class UnityResourcesLoader : AssetLoader {
        public override T LoadAsset<T>(string path) {
            return (T) Resources.Load(path, typeof(T));
        }

        public override Object[] LoadAll(string path) {
            return Resources.LoadAll(path);
        }

        public override AssetRequest LoadAssetAsync<T>(string path) {
            AsyncOperation operation = Resources.LoadAsync<T>(path);
            if (operation != null) {
                return PoolManager.Instance.GetClass<UnityResourceRequest>(System.IO.Path.GetFileNameWithoutExtension(path), operation);
            }
        
            return null;
        }

        public override AssetRequest LoadAllAsync(string path) {
            throw new NotImplementedException();
        }

        public override void UnloadAsset(Asset asset) {
            if (asset.asset is GameObject) {
                Resources.UnloadUnusedAssets();
            }
            else {
                Resources.UnloadAsset(asset.asset);
            }
        }

        public override void UnloadAsset(string path) {
            Resources.UnloadUnusedAssets();
        }

        public override bool CheckAssetType(string path, Type type) {
#if UNITY_EDITOR
            var obj = Resources.Load(path);
            return obj != null && obj.GetType() == type;
#else
        return false;
#endif
        }

        public override void Dispose() {
            PoolManager.Instance.ReleaseAllClass<UnityResourceRequest>();
        }
    }
}