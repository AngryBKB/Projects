using System.Collections;
using Framework.Core;
using Framework.Extention;
using Framework.Logger;
using EventType = Framework.Core.EventType;

namespace Examples
{
    public class MainSceneData : ProcedureData
    {
        public UISnapshot snapshot;
    }
    
    public class MainProcedure : ExampleProcedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            Game.events.Add(EventType.OnPanelOpened, OnPanelOpened);
            Game.events.Add(EventType.OnPanelClosed, OnPanelClosed);
            
            GameEntry.sound.PlaySound(1);
            yield return GameEntry.ui.OpenUI(UIType.Main);

            var sceneData = GameEntry.procedure.GetData(this);
            if (sceneData is MainSceneData data && data.snapshot != null)
            {
                yield return data.snapshot.Open();
            }

            GameEntry.ui.uiRoot.GetUICamera().orthographic = false;

            yield return FadeOut();
            GameEntry.ui.enableEscape = true;
        }
        
        private static void OnPanelOpened(object[] args)
        {
            Log.Debug($"{(UIType) args[0]} opened");
        }

        private static void OnPanelClosed(object[] args)
        {
            Log.Debug($"{(UIType) args[0]} closed");
        }

        public override IEnumerator Leave()
        {
            GameEntry.ui.enableEscape = false;
            yield return FadeIn();
            Game.events.Remove(EventType.OnPanelClosed, OnPanelClosed);
            Game.events.Remove(EventType.OnPanelOpened, OnPanelOpened);
            GameEntry.pool.ClearObjectPool();
            GameEntry.pool.ClearClassPool();

            var sceneData = new MainSceneData { snapshot = GameEntry.ui.CreateSnapshot(2) };
            GameEntry.procedure.SaveData(this, sceneData);
            GameEntry.ui.CloseAllUI(true);

            yield return base.Leave();
        }
    }
}
