using UnityEngine;

namespace Framework.Core {
    internal class UnityResourceRequest : AssetRequest {
        public override bool isDone {
            get { return assetOperation != null ? assetOperation.isDone : false; }
        }
    
        protected override void OnSpawn(params object[] args) {
            name = (string)args[0];
            assetOperation = (AsyncOperation)args[1];
            assetOperation.completed += _ => {
                asset = ((ResourceRequest)assetOperation).asset;
                _completed.Invoke(asset);
            };
        }

        private UnityResourceRequest() {
        
        }
    }
}