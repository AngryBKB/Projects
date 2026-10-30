using System.Collections;
using Framework.Core;
using Framework.Core.Extension;
using Framework.Logger;
using Framework.Core.Game;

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
            GameApplication.events.Add(UIEventType.OnUIOpened, OnUIOpened);
            GameApplication.events.Add(UIEventType.OnUIClosed, OnUIClosed);
            
            GameEntry.sound.PlaySound(1);
            yield return GameEntry.ui.OpenUI(UIType.Main);

            var sceneData = GameEntry.procedure.GetData(this);
            if (sceneData is MainSceneData data && data.snapshot != null)
            {
                yield return data.snapshot.OpenAsync();
            }

            GameEntry.ui.uiRoot.GetUICamera().orthographic = false;

            yield return FadeOut();
        }

        private static void OnUIOpened(object[] args)
        {
            var operation = (UIOperation)args[0];
            Log.DebugFormat("{0} UI opened", (UIType) operation.id);
        }

        private static void OnUIClosed(object[] args)
        {
            var operation = (UIOperation)args[0];
            Log.DebugFormat("{0} UI closed", (UIType) operation.id);
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameApplication.events.Remove(UIEventType.OnUIClosed, OnUIClosed);
            GameApplication.events.Remove(UIEventType.OnUIOpened, OnUIOpened);
            GameEntry.pool.ClearObjectPool();
            GameEntry.pool.ClearClassPool();

            var sceneData = new MainSceneData { snapshot = GameEntry.ui.CreateSnapshot(2) };
            GameEntry.procedure.SaveData(this, sceneData);
            GameEntry.ui.CloseAllUI(true);

            GameEntry.ui.uiRoot.GetUICamera().orthographic = true;

            yield return base.Leave();
        }
    }
}
