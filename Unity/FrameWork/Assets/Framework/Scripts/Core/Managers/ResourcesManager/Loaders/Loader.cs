using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal interface ILoader {
        T LoadAsset<T>(string path) where T : Object;

        Object[] LoadAll(string path);

        AssetRequest LoadAssetAsync<T>(string path) where T : Object;
        
        AssetRequest LoadAllAsync(string path);

        void UnloadAsset(Asset asset);
        
        void UnloadAsset(string path);

        AsyncOperation UnloadUnusedAssets();
        
        bool CheckAssetType(string path, Type type);

        void Dispose();
    }

    internal abstract class AssetLoader : ILoader {
        public abstract T LoadAsset<T>(string path) where T : Object;

        public abstract Object[] LoadAll(string path);

        public abstract AssetRequest LoadAssetAsync<T>(string path) where T : Object;

        public abstract AssetRequest LoadAllAsync(string path);

        public abstract void UnloadAsset(Asset asset);
        
        public abstract void UnloadAsset(string path);

        public virtual AsyncOperation UnloadUnusedAssets() {
            return Resources.UnloadUnusedAssets();
        }

        public abstract bool CheckAssetType(string path, Type type);

        public virtual void Dispose() {
        
        }
    }
}