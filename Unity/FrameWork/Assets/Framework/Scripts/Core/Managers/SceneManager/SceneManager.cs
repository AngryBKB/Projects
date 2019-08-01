using System;
using JetBrains.Annotations;

public sealed class SceneManager : Manager<SceneManager> {
    private IScene currentScene;
    public IScene CurrentScene {
        get => currentScene;
    }

    private SceneManager() {
          
    }

    public override void Init(params object[] args) {
        LoadScene((IScene) args[0]);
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