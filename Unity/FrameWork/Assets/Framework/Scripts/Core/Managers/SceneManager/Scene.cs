namespace Framework.Core {
    public interface IScene {
        void Enter();

        void Update();

        void Leave();
    }

    public abstract class Scene : IScene {
        public virtual void Enter() {
        
        }

        public virtual void Update() {
        
        }

        public virtual void Leave() {
        
        }
    }
}