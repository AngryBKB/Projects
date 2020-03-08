using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal interface ILoader {
        T LoadAsset<T>(string path) where T : Object;

        void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset) where T : Object;

        T LoadSubAsset<T>(string path, string subAssetName) where T : Object;

        void LoadSubAssetAsync<T>(string path, string subAssetName, Callback<Object> onLoadedSubAsset) where T : Object;

        T[] LoadWithSubAssets<T>(string path) where T : Object;

        void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) where T : Object;

        void UnloadAsset(Object obj);

        void UnloadAssets<T>(T[] objs) where T : Object;

        void UnloadUnusedAssets();

        void Dispose();
    }

    internal abstract class AssetLoader : ILoader {
        public virtual void Init() {
        
        }
        
        public abstract T LoadAsset<T>(string path) where T : Object;

        public abstract void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset) where T : Object;
        
        public abstract T LoadSubAsset<T>(string path, string subAssetName) where T : Object;
        
        public abstract void LoadSubAssetAsync<T>(string path, string subAssetName, Callback<Object> onLoadedSubAsset) where T : Object;

        public abstract T[] LoadWithSubAssets<T>(string path) where T : Object;

        public abstract void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) where T : Object;

        public abstract void UnloadAsset(Object obj);

        public virtual void UnloadAssets<T>(T[] objs) where T : Object {
            if (objs == null || objs.Length == 0) {
                return;
            }

            foreach (var obj in objs) {
                UnloadAsset(obj);
            }
        }

        public virtual void UnloadUnusedAssets() {
            Resources.UnloadUnusedAssets();
        }

        public virtual void Update() {
        
        }

        public virtual void Dispose() {
        
        }
    }
}