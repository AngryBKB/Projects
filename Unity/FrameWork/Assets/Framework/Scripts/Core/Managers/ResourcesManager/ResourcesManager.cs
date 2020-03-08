using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Framework.Core {
    public sealed class ResourcesManager : Manager<ResourcesManager> {
        private AssetLoader loader;

        private ResourcesManager() {
            
        }
        
        public override void Init() {
#if UNITY_EDITOR
            loader = GameManager.Instance.useAssetBundle ? (AssetLoader) new AssetBundleLoader() : new UnityResourcesLoader();
#else
            loader = new AssetBundleLoader();
#endif
            loader.Init();
        }

        public override void Update(float dt) {
            loader.Update();
        }

        public T LoadAsset<T>(string path) where T : Object {
            return loader.LoadAsset<T>(path);
        }

        public void LoadAssetAsync<T>(string path, Callback<Object> onLoadedAsset) where T : Object {
            loader.LoadAssetAsync<T>(path, onLoadedAsset);
        }

        public T LoadSubAsset<T>(string path, string subAssetName) where T : Object {
            return loader.LoadSubAsset<T>(path, subAssetName);
        }

        public void LoadSubAssetAsync<T>(string path, string subAssetName, Callback<Object> onLoadedSubAsset) where T : Object {
            loader.LoadSubAssetAsync<T>(path, subAssetName, onLoadedSubAsset);
        }
    
        public T[] LoadWithSubAssets<T>(string path) where T : Object {
            return loader.LoadWithSubAssets<T>(path);
        }

        public void LoadWithSubAssetsAsync<T>(string path, Callback<Object[]> onLoadedWithSubAssets) where T : Object {
            loader.LoadWithSubAssetsAsync<T>(path, onLoadedWithSubAssets);
        }

        public void UnloadAsset(Object obj) {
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
        }
        
#if UNITY_EDITOR
        public override string ToString() {
            return loader.ToString();
        }
#endif
    }
}