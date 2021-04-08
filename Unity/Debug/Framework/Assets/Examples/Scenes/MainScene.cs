using System.Collections.Generic;
using Framework.Core;
using UnityEngine;
using Cysharp.Threading.Tasks;
using EventType = Framework.Core.EventType;
using Framework;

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
            Log.Debug("enter main scene");

            await base.Enter();
            Game.events.Add(EventType.OnPanelOpened, OnPanelOpened);
            Game.events.Add(EventType.OnPanelClosed, OnPanelClosed);
            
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
            Log.Debug($"{(UIType) args[0]} opened");
        }

        private static void OnPanelClosed(object[] args)
        {
            Log.Debug($"{(UIType) args[0]} closed");
        }

        public override async UniTask Leave()
        {
            Game.events.Remove(EventType.OnPanelClosed, OnPanelClosed);
            Game.events.Remove(EventType.OnPanelOpened, OnPanelOpened);
            PoolManager.Instance.ClearObjectPool();
            PoolManager.Instance.ClearClassPool();
            UIManager.Instance.CloseUI(UIType.Test1);

            sceneData = new MainSceneData {panels = UIManager.Instance.curOpenedPanelsWithArgs};
            UIManager.Instance.CloseAllUI(true);

            Log.Debug("leave main scene");
            await base.Leave();
        }
    }
}
