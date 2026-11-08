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
            GameApplication.eventBus.Subscribe<UIOpenedEvent>(OnUIOpened);
            GameApplication.eventBus.Subscribe<UIClosedEvent>(OnUIClosed);
            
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

        private static void OnUIOpened(in UIOpenedEvent arg)
        {
            Log.DebugFormat("{0} UI opened", (UIType) arg.operation.id);
        }

        private static void OnUIClosed(in UIClosedEvent arg)
        {
            Log.DebugFormat("{0} UI closed", (UIType) arg.operation.id);
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameApplication.eventBus.Unsubscribe<UIClosedEvent>(OnUIClosed);
            GameApplication.eventBus.Unsubscribe<UIOpenedEvent>(OnUIOpened);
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
