using System;
using Cysharp.Threading.Tasks;

namespace Framework.Core {
    public interface IScene {
        UniTask Enter();

        void Update();

        UniTask Leave();

        void Dispose();
    }

    public abstract class Scene : IScene, IDisposable {
        public virtual async UniTask Enter() {
            await UniTask.NextFrame();
        }

        public virtual void Update() {
        
        }

        public virtual async UniTask Leave() {
            await UniTask.NextFrame();
        }

        public void Dispose() {
            
        }
    }
}