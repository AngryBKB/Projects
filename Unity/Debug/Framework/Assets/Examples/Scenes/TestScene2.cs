using System;
using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

namespace Examples
{
    public class TestScene2 : ExampleScene
    {
        private SceneAsset sceneAsset;

        public override async UniTask Enter()
        {
            await base.Enter();
            Debug.Log("enter test scene2");
            sceneAsset = (SceneAsset) await Assets.LoadSceneTask("Scenes/Scene1");
        }

        public override void Update()
        {
            base.Update();
            if (Input.GetKeyDown(KeyCode.Y))
            {
                Framework.Core.SceneManager.Instance.LoadScene<MainScene>().Forget();
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                var go = CreateObject("aaa");
                go.transform.localPosition = Vector3.zero;
            }
        }

        public override GameObject CreateObject(string name, params Type[] components)
        {
            var go = base.CreateObject(name, components);
            SceneManager.MoveGameObjectToScene(go, sceneAsset.scene);
            return go;
        }

        public override async UniTask Leave()
        {
            Debug.Log("Leave test scene2");
            await sceneAsset.Unload();
            await base.Leave();
        }

        public override void Dispose()
        {
            sceneAsset.Unload();
            base.Dispose();
        }
    }
}