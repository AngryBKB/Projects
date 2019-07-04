using System;

public interface IManager {
    void Init();
    void Init(Action callback, params object[] args);
    void Dispose();
}

public class ManagerBase<T> : Singleton<T>, IManager where T : ManagerBase<T> {
    public virtual void Init() {
        
    }

    public virtual void Init(Action callback, params object[] args) {
        
    }

    public virtual void Dispose() {
        
    }

    public sealed override void OnSingletonInit() {
        base.OnSingletonInit();
    }
}