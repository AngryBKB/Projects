using UnityEngine;

public interface IReusable {
    bool isActive { get; }
    
    IPool pool { get; }

    void Init(IPool p);
    
    void Spawn(params object[] args);
    
    void Unspawn();
}

[DisallowMultipleComponent]
public abstract class ReusableObject : MonoBehaviour, IReusable {
    public bool isActive { get; private set; }
    
    public IPool pool { get; private set; }

    public void Init(IPool p) {
        pool = p;
    }
    
    public void Spawn(params object[] args) {
        transform.SetParent(null);
        gameObject.SetActive(true);
        isActive = true;
        OnSpawn(args);
    }

    protected virtual void OnSpawn(params object[] args) {
        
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
    
    public void Spawn(params object[] args) {
        isActive = true;
        OnSpawn(args);
    }

    protected virtual void OnSpawn(params object[] args) {
        
    }

    public void Unspawn() {
        OnUnspawn();
        isActive = false;
    }

    protected virtual void OnUnspawn() {
        
    }
}