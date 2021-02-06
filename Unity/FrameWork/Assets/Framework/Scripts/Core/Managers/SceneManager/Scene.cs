using System.Collections;

namespace Framework.Core {
    public interface IScene {
        IEnumerator Enter();

        void Update();

        IEnumerator Leave();

        void LeaveImmediate();
    }

    public abstract class Scene : IScene {
        public virtual IEnumerator Enter() {
            yield return null;
        }

        public virtual void Update() {
        
        }

        public virtual IEnumerator Leave() {
            yield return null;
        }

        public virtual void LeaveImmediate() {
            
        }
    }
}