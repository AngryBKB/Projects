using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    internal class Asset : RefCounterWithEvent {
        public int id { get; protected set; }
        
        public string name { get; protected set; }
    
        public Object asset { get; protected set; }
        
        public readonly Dictionary<string, Asset> subAssets = new Dictionary<string, Asset>();

        protected Asset() {
        
        }

        protected override void OnSpawn(params object[] args) {
            asset = (Object) args[0];
            id = asset.GetHashCode();
            name = asset.name;
        }

        protected override void OnUnspawn() {
            id = -1;
            name = "";
            asset = null;
            
            foreach (var subAsset in subAssets.Values) {
                PoolManager.Instance.ReleaseClass(subAsset);
            }
            
            subAssets.Clear();

            base.OnUnspawn();
        }

        public virtual Asset GetSubAsset(string subAssetName) {
            return null;
        }

        public virtual Asset[] GetAllAssets() {
            return null;
        }
    }
}