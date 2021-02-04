using UnityEngine;

namespace Framework.Core {
    public class AssetBundleAsset : Asset {
        private readonly AssetBundleFile file;

        internal AssetBundleAsset(AssetBundleFile file, Object[] assets) : base(assets)
        {
            file.Retain();
            this.file = file;
        }

        protected override void OnZeroRefCount()
        {
            file.Release();
            base.OnZeroRefCount();
        }
    }
}