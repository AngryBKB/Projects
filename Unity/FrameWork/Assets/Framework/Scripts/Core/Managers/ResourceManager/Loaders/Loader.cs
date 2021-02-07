using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal interface ILoader {
        void Init();
        
        Asset LoadAsset<T>(string path) where T : Object;

        void LoadAssetAsync<T>(string path, Callback<Asset> onLoadedAsset) where T : Object;
        
        // T[] LoadWithSubAssets<T>(string path) where T : Object;
        //
        // void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) where T : Object;

        //void UnloadAsset(Object obj);

        //void UnloadAssets<T>(T[] objs) where T : Object;

        AsyncOperation UnloadUnusedAssets();
    }

    internal abstract class AssetLoader : ILoader, IDisposable {
        public virtual void Init() {
            AssetLoadAsyncHelper.Init();
        }
        
        public abstract Asset LoadAsset<T>(string path) where T : Object;

        public abstract void LoadAssetAsync<T>(string path, Callback<Asset> onLoadedAsset) where T : Object;
        
        //public abstract T LoadSubAsset<T>(string path, string subAssetName) where T : Object;
        
        //public abstract void LoadSubAssetAsync<T>(string path, string subAssetName, Callback<Object> onLoadedSubAsset) where T : Object;

        // public abstract T[] LoadWithSubAssets<T>(string path) where T : Object;
        //
        // public abstract void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) where T : Object;

        //public abstract void UnloadAsset(Object obj);

        // public virtual void UnloadAssets<T>(T[] objs) where T : Object {
        //     if (objs == null || objs.Length == 0) {
        //         return;
        //     }
        //
        //     foreach (var obj in objs) {
        //         UnloadAsset(obj);
        //     }
        // }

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