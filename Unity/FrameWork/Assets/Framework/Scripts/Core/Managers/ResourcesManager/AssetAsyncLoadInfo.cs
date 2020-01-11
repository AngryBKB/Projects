using System;
using System.Collections.Generic;
using Object = UnityEngine.Object;

namespace Framework.Core {
    internal class AssetAsyncLoadInfo : ReusableClass {
        public string path { get; private set; }
        
        public Type type { get; private set; }
        
        public readonly List<Callback<Object>> onLoadeds = new List<Callback<Object>>();

        private AssetAsyncLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            path = (string) args[0];
            type = (Type) args[1];
        }

        protected override void OnUnspawn() {
            path = "";
            type = null;
            onLoadeds.Clear();
        }
    }
}