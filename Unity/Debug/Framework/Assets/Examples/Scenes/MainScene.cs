using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using Cysharp.Threading.Tasks;
using EventType = Framework.Core.EventType;

namespace Examples
{
    public class MainSceneData : SceneData
    {
        public List<KeyValuePair<int, object[]>> panels = new List<KeyValuePair<int, object[]>>();
    }
    
    public class MainScene : ExampleScene
    {
        public override async UniTask Enter()
        {
            Debug.Log("enter test scene");

            await base.Enter();
            EventManager.Register(EventType.OnPanelOpened, OnPanelOpened);
            EventManager.Register(EventType.OnPanelClosed, OnPanelClosed);
            
            AudioManager.Instance.PlayBGM("Audios/BGM/WeightOfTheWorld(EnglishVersion)");
            await UIManager.Instance.OpenUITask(UIType.Test1);

            if (sceneData is MainSceneData data)
            {
                foreach (var panel in data.panels)
                {
                    await UIManager.Instance.OpenUITask(panel.Key, panel.Value);
                }
            }
        }
        
        private static void OnPanelOpened(object[] args)
        {
            Debug.Log($"{(UIType) args[0]} opened");
        }

        private static void OnPanelClosed(object[] args)
        {
            Debug.Log($"{(UIType) args[0]} closed");
        }

        public override async UniTask Leave()
        {
            EventManager.Unregister(EventType.OnPanelClosed, OnPanelClosed);
            EventManager.Unregister(EventType.OnPanelOpened, OnPanelOpened);
            UIManager.Instance.CloseUI(UIType.Test1);

            sceneData = new MainSceneData {panels = UIManager.Instance.curOpenedPanelsWithArgs};
            UIManager.Instance.CloseAllUI(true);

            Debug.Log("leave test scene");
            await base.Leave();
        }
    }
}
