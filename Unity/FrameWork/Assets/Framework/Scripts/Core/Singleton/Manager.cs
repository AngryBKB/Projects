
namespace Framework.Core {
    public interface IManager {
        void Awake();

        void Start();

        void Update(float dt);
    
        void Dispose();
    }

    public abstract class Manager<T> : Singleton<T>, IManager where T : Manager<T> {
        public virtual void Awake() {
        
        }

        public virtual void Start() {
            
        }

        public virtual void Update(float dt) {
            
        }

        public virtual void Dispose() {
        
        }

        public sealed override void OnSingletonInit() {
        
        }
    }
}