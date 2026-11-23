using System.Collections;
using Framework.Core;
using Framework.Core.Extension;
using Framework.Core.Game;

namespace Examples
{
    public class NightForestProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            sceneAsset = Assets.current.LoadScene("Scenes/Night/Scene1.unity") as SceneAsset;
            yield return sceneAsset;
            
            yield return GameContext.ui.OpenUI(UIType.NightForest);
            yield return FadeOut();
        }

        protected override void OnEscape(in UIEscapeEvent arg)
        {
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameContext.ui.CloseAllUI(true);
            yield return Assets.current.UnloadScene("Scenes/Night/Scene1.unity");
            yield return base.Leave();
        }
    }
}