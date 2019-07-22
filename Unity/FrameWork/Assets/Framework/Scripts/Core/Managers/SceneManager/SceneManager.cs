using System;
using JetBrains.Annotations;

public sealed class SceneManager : Manager<SceneManager> {
    private IScene currentScene;
    public IScene CurrentScene {
        get => currentScene;
    }

    private SceneManager() {
          
    }

    public override void Init(Callback callback, params object[] args) {
        if (args != null && args.Length > 0 && args[0] is IScene scene) {
            LoadScene(scene);
        }
        callback?.Invoke();
    }

    public void LoadScene([NotNull]IScene scene) {
        currentScene?.Leave();

        currentScene = scene;
        currentScene.Enter();
    }

    public void LoadSceneAsync([NotNull] IScene scene) {
        LoadScene(scene);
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