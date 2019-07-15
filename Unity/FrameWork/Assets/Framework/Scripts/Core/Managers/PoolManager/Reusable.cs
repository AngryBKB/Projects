using UnityEngine;

public interface IReusable {
    int pool { get; set; }
    
    void OnSpawn();
    
    void OnUnspawn();
}

public abstract class ReusableObject : MonoBehaviour, IReusable {
    public bool activeSelf {
        get { return gameObject.activeSelf; }
        set { gameObject.SetActive(value); }
    }
    
    public int pool { get; set; }
    
    public virtual void OnSpawn() {
        
    }

    public virtual void OnUnspawn() {
        
    }

    public void UnspawnSelf() {
        PoolManager.Instance.Unspawn(this);
    }
}

public abstract class ReusableClass : IReusable {
    public int pool { get; set; }
    
    public virtual void OnSpawn() {
    }

    public virtual void OnUnspawn() {
        
    }
}