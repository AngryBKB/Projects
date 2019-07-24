using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public abstract class AssetRequest : ReusableClass {
    public string name { get; protected set; }
    
    public Object asset { get; protected set; }

    protected AsyncOperation assetOperation;

    public virtual float progress {
        get { return 0; }
    }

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