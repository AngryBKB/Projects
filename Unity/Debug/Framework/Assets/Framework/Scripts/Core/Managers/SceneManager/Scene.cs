using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Framework.Core
{
    public interface IScene
    {
        SceneData sceneData { get; set; }
        
        UniTask Enter();

        void Update();

        UniTask Leave();

        void Dispose();
    }

    public abstract class Scene : IScene, IDisposable
    {
        public SceneData sceneData { get; set; }

        public virtual async UniTask Enter()
        {
            await UniTask.NextFrame();
        }

        public virtual void Update()
        {
        }

        public virtual async UniTask Leave()
        {
            await UniTask.NextFrame();
        }

//        public virtual GameObject CreateObject(string name, params Type[] components)
//        {
//            var go = new GameObject(name, components);
//            return go;
//        }

        public virtual void Dispose()
        {
        }
    }
}