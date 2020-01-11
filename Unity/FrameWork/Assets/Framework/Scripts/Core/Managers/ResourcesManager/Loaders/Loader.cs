using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal interface ILoader {
        T LoadAsset<T>(string path) where T : Object;

        AssetRequest LoadAssetAsync(string path, Type type);

        void UnloadAsset(Asset asset);
        void UnloadAsset(string path);

        AsyncOperation UnloadUnusedAssets();
        bool CheckAssetType(string path, Type type);

        void Dispose();
    }

    internal abstract class AssetLoader : ILoader {
        public abstract T LoadAsset<T>(string path) where T : Object;

        public abstract AssetRequest LoadAssetAsync(string path, Type type);
    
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