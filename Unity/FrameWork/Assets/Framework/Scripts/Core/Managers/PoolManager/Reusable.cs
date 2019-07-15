using UnityEngine;

public interface IReusable {
    bool activeSelf { get; set; }
    
    string poolName { get; set; }
    
    void OnSpawn();
    
    void OnUnspawn();
}

[DisallowMultipleComponent]
public abstract class ReusableObject : MonoBehaviour, IReusable {
    public bool activeSelf {
        get { return gameObject.activeSelf; }
        set { gameObject.SetActive(value); }
    }
    
    public string poolName { get; set; }
    
    public virtual void OnSpawn() {
        
    }

    public virtual void OnUnspawn() {
        
    }

    public void UnspawnSelf() {
        PoolManager.Instance.Release(this);
    }
}

public abstract class ReusableClass : IReusable {
    public bool activeSelf { get; set; }
    
    public string poolName { get; set; }
    
    public virtual void OnSpawn() {
    }

    public virtual void OnUnspawn() {
        
    }
}