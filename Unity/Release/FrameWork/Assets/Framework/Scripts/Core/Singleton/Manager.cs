
namespace Framework.Core {
    public interface IManager {
        void Awake();

        void Start();

        void Update();

        void Dispose();
    }

    public abstract class Manager<T> : Singleton<T>, IManager where T : Manager<T> {
        public virtual void Start() {
            
        }

        public virtual void Update() {
            
        }
    }
}