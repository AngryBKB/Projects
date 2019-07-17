using UnityEngine;

public interface IReusable {
    bool isActive { get; }
    
    IPool pool { get; }

    void Init(IPool p);
    
    void Spawn();
    
    void Unspawn();
}

[DisallowMultipleComponent]
public abstract class ReusableObject : MonoBehaviour, IReusable {
    public bool isActive { get; private set; }
    
    public IPool pool { get; private set; }

    public void Init(IPool p) {
        pool = p;
    }
    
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
}

public abstract class ReusableClass : IReusable {
    public bool isActive { get; private set; }
    
    public IPool pool { get; private set; }

    public void Init(IPool p) {
        pool = p;
    }
    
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