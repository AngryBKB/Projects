using UnityEngine;

public interface IReusable {
    GameObject gameObject { get; }
    
    Transform transform { get; }
    
    string name { get; set; }
    
    int pool { get; set; }
    
    void OnSpawn();
    
    void OnUnspawn();
}

public abstract class ReusableObject : MonoBehaviour, IReusable {
    public int pool { get; set; }
    
    public virtual void OnSpawn() {
        
    }

    public virtual void OnUnspawn() {
        
    }

    public void UnspawnSelf() {
        PoolManager.Instance.Unspawn(gameObject);
    }
}