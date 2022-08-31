using System;
using System.Collections.Generic;

namespace Framework.Core
{
    public sealed class SceneManager : Manager
    {
        private readonly Dictionary<Type, SceneData> datas = new Dictionary<Type, SceneData>();
        public Scene last { get; private set; }
        public Scene current { get; private set; }
        private SceneOperation operation;

        public bool isLoading
        {
            get
            {
                return operation != null;
            }
        }

        public SceneOperation LoadScene<T>() where T : Scene, new()
        {
            var scene = new T();
            return LoadScene(scene);
        }

        public SceneOperation LoadScene(Scene scene)
        {
            if (isLoading)
            {
                return null;
            }

            operation = new SceneOperation(current, scene);
            StartCoroutine(operation.Load());
            return operation;
        }

        public override void Update()
        {
            if (isLoading)
            {
                if (operation.isDone)
                {
                    last = current;
                    current = operation.scene;
                    operation = null;
                }
            }
            else
            {
                current?.Update();
            }
        }

        public void SaveData(Scene scene, SceneData sceneData)
        {
            if (scene == null)
            {
                return;
            }

            if (sceneData == null)
            {
                datas.Remove(scene.GetType());
            }
            else
            {
                datas[scene.GetType()] = sceneData;
            }
        }

        public SceneData GetData(Scene scene)
        {
            if (scene == null)
            {
                return null;
            }
            
            datas.TryGetValue(scene.GetType(), out var data);
            return data;
        }

        public void ClearDatas()
        {
            datas.Clear();
        }

        public override void Dispose()
        {
            if (current != null)
            {
                current.Dispose();
                current = null;
            }

            operation = null;
            base.Dispose();
        }
    }
}