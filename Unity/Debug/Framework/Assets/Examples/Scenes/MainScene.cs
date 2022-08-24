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
            
            GameEntry.sound.PlayBGM("Audios/BGM/WeightOfTheWorld(EnglishVersion).mp3");
            await GameEntry.ui.OpenUITask(UIType.Test1);

            if (sceneData is MainSceneData data)
            {
                foreach (var panel in data.panels)
                {
                    await GameEntry.ui.OpenUITask(panel.Key, panel.Value);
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
            GameEntry.pool.ClearObjectPool();
            GameEntry.pool.ClearClassPool();
            GameEntry.ui.CloseUI(UIType.Test1);

            sceneData = new MainSceneData { panels = GameEntry.ui.curOpenedPanelsWithArgs };
            GameEntry.ui.CloseAllUI(true);

            Log.Debug("leave main scene");
            await base.Leave();
        }
    }
}
