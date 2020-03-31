using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    internal class AssetBundleAsset : Asset {

        private AssetBundleAsset() {
            
        }

        //protected override void OnSpawn(params object[] args) {
            // if (args[0] is Object[]) {
            //     var assets = (Object[]) args[0];
            //     base.OnSpawn(assets[0]);
            //     
            //     for (var i = 1; i < assets.Length; i++) {
            //         var subAsset = PoolManager.Instance.GetClass<AssetBundleAsset>(assets[i]);
            //     
            //         // subAsset.onRetainOneRefCount = OnSubAssetRetainOneRefCount;
            //         // subAsset.onReleaseZeroRefCount = OnSubAssetReleaseZeroRefCount;
            //
            //         subAssets.Add(subAsset.name, subAsset);
            //     }
            // }
            // else {
            //     base.OnSpawn(args[0]);
            // }
        //}

        // private void OnSubAssetRetainOneRefCount(RefCounter refCounter) {
        //     Retain();
        // }
        //
        // private void OnSubAssetReleaseZeroRefCount(RefCounter refCounter) {
        //     Release();
        // }
    }
}