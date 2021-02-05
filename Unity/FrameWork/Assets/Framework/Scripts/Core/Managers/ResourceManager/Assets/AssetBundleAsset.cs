using UnityEngine;

namespace Framework.Core {
    public class AssetBundleAsset : Asset {
        private AssetBundleFile file;

        internal AssetBundleAsset(AssetBundleFile file, Object[] assets) : base(assets)
        {
            this.file = file;
        }

        protected override void OnRetainOneRef()
        {
            base.OnRetainOneRef();
            file.Retain();
        }

        protected override void OnReleaseZeroRef()
        {
            file.Release();
            base.OnReleaseZeroRef();
        }

        public override void Dispose()
        {
            file = null;
            base.Dispose();
        }
    }
}