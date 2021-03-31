using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;

namespace Framework.Core
{
    public sealed class SceneManager : Manager<SceneManager>
    {
        private readonly Dictionary<Type, SceneData> datas = new Dictionary<Type, SceneData>();
        
        public bool isLoading { get; private set; }

        public Scene current { get; private set; }

        private SceneManager()
        {
        }

        public override void Start()
        {
            base.Start();
            isLoading = false;
        }

        public async UniTask LoadScene<T>() where T : Scene, new()
        {
            var scene = new T();
            await LoadScene(scene);
        }

        public async UniTask LoadScene(Scene scene)
        {
            if (isLoading)
            {
                return;
            }

            isLoading = true;
            if (current != null)
            {
                await current.Leave();
                SaveData(current);
            }

            DOTween.KillAll();
            await Assets.UnloadUnusedAssets();

            current = scene;
            GetData(current);
            await current.Enter();
            isLoading = false;
        }

        public void SaveData(Scene scene)
        {
            if (scene?.sceneData == null)
            {
                return;
            }
            
            datas[scene.GetType()] = scene.sceneData;
        }

        public void GetData(Scene scene)
        {
            if (scene == null)
            {
                return;
            }
            
            datas.TryGetValue(scene.GetType(), out var data);
            scene.sceneData = data;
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

            isLoading = false;
            base.Dispose();
        }

        public override void Update()
        {
            if (!isLoading)
            {
                current?.Update();
            }
        }
    }
}