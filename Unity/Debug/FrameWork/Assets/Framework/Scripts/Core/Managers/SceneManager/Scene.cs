using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Framework.Core
{
    public interface IScene
    {
        UniTask Enter();

        void Update();

        UniTask Leave();

        GameObject CreateObject(string name, params Type[] components);

        void Dispose();
    }

    public abstract class Scene : IScene, IDisposable
    {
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

        public virtual GameObject CreateObject(string name, params Type[] components)
        {
            var go = new GameObject(name, components);
            return go;
        }

        public void Dispose()
        {
        }
    }
}