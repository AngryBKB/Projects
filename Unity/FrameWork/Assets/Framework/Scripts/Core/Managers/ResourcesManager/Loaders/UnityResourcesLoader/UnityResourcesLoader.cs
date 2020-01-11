using System;
using UnityEngine;

namespace Framework.Core {
    internal class UnityResourcesLoader : AssetLoader {
        public override T LoadAsset<T>(string path) {
            return (T) Resources.Load(path, typeof(T));
        }

        public override AssetRequest LoadAssetAsync(string path, Type type) {
            AsyncOperation operation = Resources.LoadAsync(path, type);
            if (operation != null) {
                return PoolManager.Instance.GetClass<ResourceRequest>(System.IO.Path.GetFileNameWithoutExtension(path), operation);
            }
        
            return null;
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
            PoolManager.Instance.ReleaseAllClass<ResourceRequest>();
        }
    }
}