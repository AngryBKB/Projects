using Framework.Core;
using UnityEngine;
using Cysharp.Threading.Tasks;
using EventType = Framework.Core.EventType;

namespace Examples
{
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
            Debug.Log("leave test scene");
            await base.Leave();
        }
    }
}
