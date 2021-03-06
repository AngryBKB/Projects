using Framework.Core;
using UnityEngine;
using Cysharp.Threading.Tasks;
using EventType = Framework.Core.EventType;

namespace Examples
{
    public enum UIType
    {
        Test1 = 1,
        Test2 = 2,
        QuitApp = 3,
        Loading = 4,
        Setting = 5,
        VideoPlayer = 6,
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

    public class TestScene : Scene
    {
        public override async UniTask Enter()
        {
            await base.Enter();

            Debug.Log("enter test scene");
            EventManager.Register(EventType.OnPanelOpened, OnPanelOpened);
            EventManager.Register(EventType.OnPanelClosed, OnPanelClosed);
            EventManager.Register(EventType.OnEscape, OnEscape);

            AudioManager.Instance.PlayBGM("Audios/BGM/WeightOfTheWorld(EnglishVersion)");
            UIManager.Instance.OpenUI(UIType.Test1);
        }

        private static void OnEscape(object[] args)
        {
            UIManager.Instance.OpenUI(UIType.QuitApp);
        }

        private static void OnPanelOpened(object[] args)
        {
            Debug.Log($"{(UIType) args[0]} opened");
        }

        private static void OnPanelClosed(object[] args)
        {
            Debug.Log($"{(UIType) args[0]} closed");
        }

        public override void Update()
        {
        }

        public override async UniTask Leave()
        {
            EventManager.Unregister(EventType.OnPanelClosed, OnPanelClosed);
            EventManager.Unregister(EventType.OnPanelOpened, OnPanelOpened);
            EventManager.Unregister(EventType.OnEscape, OnEscape);
            UIManager.Instance.CloseUI(UIType.Test1);
            Debug.Log("leave test scene");
            await base.Leave();
        }
    }
}
