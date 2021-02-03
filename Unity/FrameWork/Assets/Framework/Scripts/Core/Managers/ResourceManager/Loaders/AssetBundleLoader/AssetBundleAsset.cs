using UnityEngine;

namespace Framework.Core {
    public class AssetBundleAsset : Asset {
        private readonly AssetBundleFile file;

        internal AssetBundleAsset(AssetBundleFile file ,Object[] assets) : base(assets) {
            this.file = file;
            this.file.Retain();
        }

        public override void Dispose() {
            file.Release();
            base.Dispose();
        }
    }
}