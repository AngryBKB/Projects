using System;

namespace Framework.Core {
    public sealed class SceneManager : Manager<SceneManager> {
        public IScene currentScene { get; private set; }

        private SceneManager() {
          
        }

        public void LoadScene(IScene scene) {
            if (scene == null) {
                throw new ArgumentNullException();
            }
        
            currentScene?.Leave();
            currentScene = scene;
            currentScene.Enter();
        }

        public void LoadSceneAsync(IScene scene) {
            if (scene == null) {
                throw new ArgumentNullException();
            }
        
            // TODO
            LoadScene(scene);
        }

        public override void Dispose() {
            currentScene?.Leave();
            currentScene = null;
        
            base.Dispose();
        }

        public override void Update(float dt) {
            currentScene?.Update();
        }
    }
}