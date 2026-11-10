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
            GlobalEvent.Subscribe<UIOpenedEvent>(OnUIOpened);
            GlobalEvent.Subscribe<UIClosedEvent>(OnUIClosed);
            
            GameContext.sound.PlaySound(1);
            yield return GameContext.ui.OpenUI(UIType.Main);

            var sceneData = GameContext.procedure.GetData(this);
            if (sceneData is MainSceneData data && data.snapshot != null)
            {
                yield return data.snapshot.OpenAsync();
            }

            GameContext.ui.uiRoot.GetUICamera().orthographic = false;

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
            GlobalEvent.Unsubscribe<UIClosedEvent>(OnUIClosed);
            GlobalEvent.Unsubscribe<UIOpenedEvent>(OnUIOpened);
            GameContext.pool.ClearObjectPool();
            GameContext.pool.ClearClassPool();

            var sceneData = new MainSceneData { snapshot = GameContext.ui.CreateSnapshot(2) };
            GameContext.procedure.SaveData(this, sceneData);
            GameContext.ui.CloseAllUI(true);

            GameContext.ui.uiRoot.GetUICamera().orthographic = true;

            yield return base.Leave();
        }
    }
}
