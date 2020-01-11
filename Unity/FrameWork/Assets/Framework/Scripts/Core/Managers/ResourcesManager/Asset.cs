using UnityEngine;

namespace Framework.Core {
    internal class Asset : RefCounter {
        public int id {
            //get { return asset == null ? 0 : asset.GetInstanceID(); }
            get;
            private set;
        }

        public string path { get; private set; }
    
        public Object asset { get; private set; }

        protected override void OnSpawn(params object[] args) {
            path = args[0] as string;
            asset = args[1] as Object;

            id = asset != null ? asset.GetHashCode() : -1;
        }

        protected override void OnUnspawn() {
            id = -1;
            path = "";
            asset = null;

            base.OnUnspawn();
        }

        private Asset() {
        
        }

        protected override void OnZeroReference() {

        }
    }
}