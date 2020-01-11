using UnityEngine;

namespace Framework.Core {
    internal class AssetBundleCreateRequestInfo : ReusableClass {
        public int count;
        public AssetBundleCreateRequest createRequest;

        protected override void OnSpawn(params object[] args) {
            count = (int) args[0];
            createRequest = (AssetBundleCreateRequest) args[1];
        }

        protected override void OnUnspawn() {
            count = 0;
            createRequest = null;
        }

        private AssetBundleCreateRequestInfo() {
            
        }
    }
}