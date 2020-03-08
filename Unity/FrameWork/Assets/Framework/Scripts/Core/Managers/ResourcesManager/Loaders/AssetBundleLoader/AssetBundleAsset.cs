using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    internal class AssetBundleAsset : Asset {

        private AssetBundleAsset() {
            
        }

        protected override void OnSpawn(params object[] args) {
            if (args[0] is Object[]) {
                var assets = (Object[]) args[0];
                base.OnSpawn(assets[0]);
                
                for (var i = 1; i < assets.Length; i++) {
                    var subAsset = PoolManager.Instance.GetClass<AssetBundleAsset>(assets[i]);
                
                    subAsset.onRetainOneRefCount = OnSubAssetRetainOneRefCount;
                    subAsset.onReleaseZeroRefCount = OnSubAssetReleaseZeroRefCount;

                    subAssets.Add(subAsset.name, subAsset);
                }
            }
            else {
                base.OnSpawn(args[0]);
            }
        }

        public override Asset GetSubAsset(string subAssetName) {
            subAssets.TryGetValue(subAssetName, out var subAsset);
            return subAsset;
        }

        public override Asset[] GetAllAssets() {
            var assets = new Asset[1 + subAssets.Count];

            int index = 0;
            assets[index++] = this;
            
            foreach (var subAsset in subAssets.Values) {
                assets[index++] = subAsset;
            }

            return assets;
        }

        private void OnSubAssetRetainOneRefCount(RefCounter refCounter) {
            Retain();
        }

        private void OnSubAssetReleaseZeroRefCount(RefCounter refCounter) {
            Release();
        }
    }
}