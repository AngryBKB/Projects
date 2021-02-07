using System.Collections;
using Cysharp.Threading.Tasks;

namespace Framework.Core {
    public interface IScene {
        UniTask Enter();

        void Update();

        UniTask Leave();

        void LeaveImmediate();
    }

    public abstract class Scene : IScene {
        public virtual async UniTask Enter() {
            await UniTask.NextFrame();
        }

        public virtual void Update() {
        
        }

        public virtual async UniTask Leave() {
            await UniTask.NextFrame();
        }

        public virtual void LeaveImmediate() {
            
        }
    }
}