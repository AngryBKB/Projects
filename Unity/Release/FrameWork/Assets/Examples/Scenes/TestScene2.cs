using System;
using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;
using EventType = Framework.Core.EventType;
using Scene = Framework.Core.Scene;
using SceneManager = UnityEngine.SceneManagement.SceneManager;

namespace Examples
{
    public class TestScene2 : Scene
    {
        private SceneAsset sceneAsset;

        public override async UniTask Enter()
        {
            await base.Enter();
            Debug.Log("enter test scene2");
            sceneAsset = (SceneAsset) await Assets.LoadSceneTask("Scenes/Scene1");
            EventManager.Register(EventType.OnEscape, OnEscape);
        }

        private static void OnEscape(object[] args)
        {
            UIManager.Instance.OpenUI(UIType.QuitApp);
        }

        public override void Update()
        {
            base.Update();
            if (Input.GetKeyDown(KeyCode.T))
            {
                Framework.Core.SceneManager.Instance.LoadScene(new TestScene()).Forget();
            }

            if (Input.GetKeyDown(KeyCode.A))
            {
                var go = CreateObject("aaa");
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
            EventManager.Unregister(EventType.OnEscape, OnEscape);
            await sceneAsset.Unload();

            await base.Leave();
        }
    }
}