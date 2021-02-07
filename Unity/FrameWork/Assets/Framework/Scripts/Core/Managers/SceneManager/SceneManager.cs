using System;
using System.Collections;
using Cysharp.Threading.Tasks;

namespace Framework.Core {
    public sealed class SceneManager : Manager<SceneManager> {
        public Scene currentScene { get; private set; }

        private SceneManager() {
          
        }

        public async UniTask LoadScene(Scene scene) {
            if (currentScene != null) {
                await currentScene.Leave();
            }
            
            await Assets.UnloadUnusedAssets();
            
            currentScene = scene;
            await currentScene.Enter();
        }

        public override void Dispose() {
            if (currentScene != null) {
                currentScene.LeaveImmediate();
                currentScene = null;
            }
        
            base.Dispose();
        }

        public override void Update() {
            currentScene?.Update();
        }
    }
}