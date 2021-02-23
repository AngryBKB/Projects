using UnityEngine;

namespace Framework.Core
{
    public class ResourcesAsset : Asset {
        internal ResourcesAsset(string name) {
            this.name = name;
        }
        
        internal void Load(bool async = false) {
            if (isDone) {
                return;
            }

            if (!async) {
                var assets = Resources.LoadAll(name);
                OnAssetsLoaded(assets);
            }
        }
        
        internal override bool Update() {
            if (isDone) {
                return false;
            }
            
            var assets = Resources.LoadAll(name);
            OnAssetsLoaded(assets);
            return false;
        }
        
#if UNITY_EDITOR
        public override string ToString() {
            return $"name:{name}   ref:{refCount}   isDone:{isDone}";
        }
#endif
    }
}