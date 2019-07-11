using System;
using JetBrains.Annotations;

public class SceneManager : Manager<SceneManager> {
    private IScene currentScene;
    
    private SceneManager() {
          
    }

    public override void Init(Callback callback, params object[] args) {
        if (args != null && args.Length > 0 && args[0] is IScene scene) {
            SetupStartScene(scene);
        }
        callback?.Invoke();
    }

    public void SetupStartScene([NotNull]IScene scene) {
        if (currentScene != null) {
            throw new Exception("scenes are not empty! please use LoadScene(IScene)");
        }

        scene.Enter();
    }

    public void LoadScene([NotNull]IScene scene) {
        currentScene?.Leave();

        currentScene = scene;
        currentScene.Enter();
    }

    public void LoadSceneAsync([NotNull] IScene scene) {
        
    }

    public override void Dispose() {
        currentScene?.Leave();
        currentScene = null;
        
        base.Dispose();
    }

    public void UpdateScene() {
        currentScene?.Update();
    }
}