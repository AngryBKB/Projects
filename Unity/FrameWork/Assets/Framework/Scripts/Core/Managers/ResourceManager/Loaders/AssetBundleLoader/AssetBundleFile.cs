using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetBundleFile : RefCounter {
        public string assetBundleName { get; private set; }

        public AssetBundle assetBundle;
        private AssetBundleCreateRequest createRequest;
        
        public bool isDone { get; private set; }

        public AssetBundleFile(string assetBundleName) {
            this.assetBundleName = assetBundleName;
        }

        public void Load(bool async) {
            if (isDone) {
                return;
            }

            if (async) {
                if (createRequest == null) {
                    createRequest = AssetBundle.LoadFromFileAsync(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                }
            }
            else {
                if (createRequest == null) {
                    assetBundle = AssetBundle.LoadFromFile(AssetBundleLoader.GetAssetBundlePath(assetBundleName));
                }
                else {
                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }
                
                isDone = true;
            }
        }

        public bool Update() {
            if (isDone) {
                return false;
            }

            if (!createRequest.isDone) {
                return true;
            }

            assetBundle = createRequest.assetBundle;
            createRequest = null;
            isDone = true;
            return false;
        }
        
        public override void Dispose() {
            assetBundle.Unload(true);
            
            isDone = false;
            assetBundle = null;
            createRequest = null;
            assetBundleName = "";
        }

#if UNITY_EDITOR
        public override string ToString() {
            return $"name:{assetBundleName}   ref:{refCount}   isDone:{isDone}";
        }
#endif
    }
}