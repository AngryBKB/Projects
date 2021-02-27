using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal interface ILoader {
        void Init();
        
        Asset LoadAsset(string path);

        Asset LoadAssetAsync(string path);

        AsyncOperation UnloadUnusedAssets();

        void Dispose();
    }

    internal abstract class AssetLoader : ILoader, IDisposable {
        public virtual void Init() {
    
        }
        
        public abstract Asset LoadAsset(string path);

        public abstract Asset LoadAssetAsync(string path);

        public virtual AsyncOperation UnloadUnusedAssets() {
            var operation = Resources.UnloadUnusedAssets();
            //GC.Collect();
            return operation;
        }

        public virtual void Update() {
        
        }

        public virtual void Dispose() {
        
        }
    }
}