using UnityEngine;

public interface IReusable {
    bool isActive { get; }
    
    string poolName { get; set; }
    
    void Spawn();
    
    void Unspawn();
}

[DisallowMultipleComponent]
public abstract class ReusableObject : MonoBehaviour, IReusable {
    public bool isActive { get; private set; }
    
    public string poolName { get; set; }
    
    public void Spawn() {
        transform.SetParent(null);
        gameObject.SetActive(true);
        isActive = true;
        OnSpawn();
    }

    protected virtual void OnSpawn() {
        
    }

    public void Unspawn() {
        OnUnspawn();
        gameObject.SetActive(false);
        isActive = false;
    }

    protected virtual void OnUnspawn() {
        
    }

    public void UnspawnSelf() {
        PoolManager.Instance.Release(this);
    }
}

public abstract class ReusableClass : IReusable {
    public bool isActive { get; private set; }
    
    public string poolName { get; set; }
    
    public void Spawn() {
        isActive = true;
        OnSpawn();
    }

    protected virtual void OnSpawn() {
        
    }

    public void Unspawn() {
        OnUnspawn();
        isActive = false;
    }

    protected virtual void OnUnspawn() {
        
    }
}