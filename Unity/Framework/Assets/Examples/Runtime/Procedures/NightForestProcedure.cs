using System.Collections;
using Framework.Core;
using Framework.Extention;

namespace Examples
{
    public class NightForestProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            sceneAsset = GameEntry.assets.LoadScene("Scenes/Night/Scene1.unity") as SceneAsset;
            yield return sceneAsset;
            
            yield return GameEntry.ui.OpenUI(UIType.NightForest);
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
            GameEntry.ui.CloseAllUI(true);
            yield return sceneAsset.UnloadAsync();
            yield return base.Leave();
        }
    }
}