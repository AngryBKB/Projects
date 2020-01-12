using UnityEngine;

namespace Framework.Core {
    internal abstract class AssetRequest : ReusableClass {
        public string name { get; protected set; }
    
        public Object asset { get; protected set; }
        
        public Object[] assets { get; protected set; }

        protected AsyncOperation assetOperation;

        public virtual bool isDone {
            get { return false; }
        }

        protected Callback<Object> _completed;
        public event Callback<Object> completed {
            add {
                if (isDone) {
                    value(asset);
                }
                else {
                    _completed += value;
                }
            }
            remove { _completed -= value; }
        }


        protected override void OnUnspawn() {
            name = "";
            asset = null;
            assetOperation = null;
            _completed = null;
        }
    }
}