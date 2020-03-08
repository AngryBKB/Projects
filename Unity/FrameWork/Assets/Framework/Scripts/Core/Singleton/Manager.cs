
namespace Framework.Core {
    public interface IManager {
        void Init();

        void Update(float dt);
    
        void Dispose();
    }

    public abstract class Manager<T> : Singleton<T>, IManager where T : Manager<T> {
        public virtual void Init() {
        
        }

        public virtual void Update(float dt) {
            
        }

        public virtual void Dispose() {
        
        }

        public sealed override void OnSingletonInit() {
        
        }
    }
}