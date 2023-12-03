using System.Collections;
using Framework.Battle;
using Framework.Core;
using Framework.Extention;

namespace Examples
{
    public class BattleProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            //todo
            sceneAsset = GameEntry.assets.LoadScene("Scenes/Scene1.unity") as SceneAsset;
            yield return sceneAsset;
            
            BattleManager.Instance.Init(1);
            yield return GameEntry.ui.OpenUI(UIType.Battle);
            yield return FadeOut();
            GameEntry.ui.enableEscape = true;
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public override IEnumerator Leave()
        {
            GameEntry.ui.enableEscape = false;
            yield return FadeIn();
            BattleManager.Instance.Dispose();
            GameEntry.ui.CloseAllUI(true);
            yield return sceneAsset.UnloadAsync();
            yield return base.Leave();
        }
    }
}