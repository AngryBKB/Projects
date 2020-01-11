using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    internal class AssetBundleRequest : AssetRequest {
        public bool error { get; private set; }
        public Type type { get; private set; }
        public AssetBundle assetBundle { get; private set; }
        public readonly List<AssetBundleInfo> alreadyLoadedAssetBundles = new List<AssetBundleInfo>();
        public readonly Dictionary<string, AssetBundleCreateRequest> loadingAssetBundles = new Dictionary<string, AssetBundleCreateRequest>();
    
        private int doneCount;
        public int DoneCount {
            get { return doneCount; }
            private set {
                doneCount = value;
                if (doneCount == loadingAssetBundles.Count) {
                    if (assetBundle == null) {
                        error = true;
                        _completed.Invoke(null);
                    }
                    else {
                        assetOperation = assetBundle.LoadAssetAsync(name, type);
                        if (assetOperation == null) {
                            error = true;
                            _completed.Invoke(null);
                        }
                        else {
                            assetOperation.completed += _ => {
                                asset = ((UnityEngine.AssetBundleRequest) assetOperation).asset;
                                _completed.Invoke(asset);
                            };
                        }
                    }
                }
            }
        }

        public override bool isDone {
            get {
                return  error || assetOperation != null && assetOperation.isDone;
            }
        }

        protected override void OnSpawn(params object[] args) {
            name = (string) args[0];
            type = (Type) args[1];
            assetBundle = (AssetBundle) args[2];
        }
    
        public void AddLoadingAssetBundle(string assetBundleName, AssetBundleCreateRequest createRequest) {
            loadingAssetBundles.Add(assetBundleName, createRequest);
            if (loadingAssetBundles.Count == 1 && assetBundle == null) {
                createRequest.completed += _ => {
                    assetBundle = createRequest.assetBundle;
                    DoneCount++;
                };
            }
            else {
                createRequest.completed += _ => {
                    DoneCount++;
                };
            }
        }

        protected override void OnUnspawn() {
            error = false;
            type = null;
            assetBundle = null;
            doneCount = 0;
            loadingAssetBundles.Clear();
            base.OnUnspawn();
        }

        private AssetBundleRequest() {

        }
    }
}