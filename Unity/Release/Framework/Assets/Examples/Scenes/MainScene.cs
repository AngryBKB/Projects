using Framework.Core;
using UnityEngine;
using Cysharp.Threading.Tasks;
using EventType = Framework.Core.EventType;

namespace Examples
{
    public enum UIType
    {
        Login = 1,
        Test1 = 2,
        Test2 = 3,
        QuitApp = 4,
        Loading = 5,
        Setting = 6,
        VideoPlayer = 7,
    }

    [System.Serializable]
    public class TestClass
    {
        public int a;
        public string s;
        public bool b;

        public override string ToString()
        {
            return $"{a} {b} {s}";
        }
    }

    public class MainScene : ExampleScene
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            Debug.Log("enter test scene");
            EventManager.Register(EventType.OnPanelOpened, OnPanelOpened);
            EventManager.Register(EventType.OnPanelClosed, OnPanelClosed);


            AudioManager.Instance.PlayBGM("Audios/BGM/WeightOfTheWorld(EnglishVersion)");
            UIManager.Instance.OpenUI(UIType.Login);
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
            Debug.Log("leave test scene");
            await base.Leave();
        }
    }
}
