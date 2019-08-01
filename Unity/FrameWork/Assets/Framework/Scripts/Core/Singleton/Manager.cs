public interface IManager {
    void Init(params object[] args);
    
    //void Init(Callback callback, params object[] args);
    
    void Dispose();
}

public abstract class Manager<T> : Singleton<T>, IManager where T : Manager<T> {
    public virtual void Init(params object[] args) {
        
    }

//    public virtual void Init(Callback callback, params object[] args) {
//        
//    }

    public virtual void Dispose() {
        
    }

    public sealed override void OnSingletonInit() {
        
    }
}