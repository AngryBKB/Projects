using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    internal class Asset : RefCounterWithEvent {
        public int id { get; protected set; }
        
        public string name { get; protected set; }
    
        public Object asset { get; protected set; }
        
        public readonly Dictionary<string, Object> subAssets = new Dictionary<string, Object>();

        protected Asset() {
        
        }

        protected override void OnSpawn(params object[] args) {
            var assets = (Object[]) args[0];
            
            asset = assets[0];
            id = asset.GetHashCode();
            name = asset.name;

            for (int i = 1; i < assets.Length; i++) {
                subAssets.Add(assets[i].name, assets[i]);
            }
        }

        protected override void OnUnspawn() {
            id = -1;
            name = "";
            asset = null;

            base.OnUnspawn();
        }

        public virtual Object GetAsset(string assetName, bool main = true) {
            var temp = asset;
            if (!main) {
                subAssets.TryGetValue(assetName, out temp);
            }
            
            return temp;
        }

        public virtual Object[] GetAssets() {
            var assets = new Object[1 + subAssets.Count];

            int index = 0;
            assets[index++] = asset;
            
            foreach (var subAsset in subAssets.Values) {
                assets[index++] = subAsset;
            }

            return assets;
        }
    }
}