using System;
using System.Collections;

namespace Framework.Core {
    public sealed class SceneManager : Manager<SceneManager> {
        public Scene currentScene { get; private set; }

        private SceneManager() {
          
        }

        public IEnumerator LoadScene(Scene scene) {
            yield return currentScene?.Leave();
            currentScene = scene;
            yield return currentScene.Enter();
            //yield return Assets.UnloadUnusedAssets();
        }

        // public void LoadSceneAsync(Scene scene) {
        //     if (scene == null) {
        //         throw new ArgumentNullException();
        //     }
        //
        //     //
        //     LoadScene(scene);
        // }

        public override void Dispose() {
            currentScene?.LeaveImmediate();
            currentScene = null;
        
            base.Dispose();
        }

        public override void Update() {
            currentScene?.Update();
        }
    }
}