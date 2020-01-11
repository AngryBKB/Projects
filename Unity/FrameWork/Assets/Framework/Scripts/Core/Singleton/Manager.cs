
namespace Framework.Core {
    public interface IManager {
        void Init();
    
        //void Init(Callback callback, params object[] args);
    
        void Dispose();
    }

    public abstract class Manager<T> : Singleton<T>, IManager where T : Manager<T> {
        public virtual void Init() {
        
        }

//    public virtual void Init(Callback callback, params object[] args) {
//        
//    }

        public virtual void Dispose() {
        
        }

        public sealed override void OnSingletonInit() {
        
        }
    }
}