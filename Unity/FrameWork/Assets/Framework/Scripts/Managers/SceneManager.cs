using System;
using System.Collections.Generic;
using JetBrains.Annotations;

public class SceneManager : Manager<SceneManager> {
    private readonly Stack<IScene> scenes = new Stack<IScene>();
    
    private SceneManager() {
          
    }

    public override void Init(Callback callback, params object[] args) {
        if (args != null && args.Length > 0) {
            if (args[0] is IScene scene) {
                SetupStartScene(scene);
            }
        }
        callback?.Invoke();
    }

    public void SetupStartScene([NotNull]IScene scene) {
        if (scenes.Count != 0) {
            throw new Exception("scenes are not empty! please use PushScene(IScene)");
        }

        scene.Enter();
        scenes.Push(scene);
    }

    public void PushScene([NotNull]IScene scene) {
        if (scenes.Count > 0) {
            scenes.Peek().Pause();
        }
        
        scene.Enter();
        scenes.Push(scene);
    }

    public void PopScene() {
        if (scenes.Count == 0) {
            return;
        }
        
        scenes.Pop().Leave();

        if (scenes.Count == 0) {
            return;
        }
        
        scenes.Peek().Resume();
    }

    public void ChangeScene([NotNull]IScene scene) {
        if (scenes.Count > 0) {
            scenes.Pop().Leave();
        }
        
        scene.Enter();
        scenes.Push(scene);
    }

    public override void Dispose() {
        while (scenes.Count != 0) {
            PopScene();
        }
        
        scenes.Clear();
        
        base.Dispose();
    }

    public void UpdateScene() {
        if (scenes.Count > 0) {
            scenes.Peek().Update();
        }
    }
}