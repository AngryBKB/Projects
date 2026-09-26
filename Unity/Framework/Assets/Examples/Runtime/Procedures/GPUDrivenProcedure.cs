using System.Collections;
using Framework.Core;
using Framework.Core.Extention;
using Framework.Core.Game;

namespace Examples
{
    public class GPUDrivenProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;

        public override IEnumerator Enter()
        {
            yield return base.Enter();

            sceneAsset = Assets.current.LoadScene("Scenes/GPUDriven/Scene1.unity") as SceneAsset;
            yield return sceneAsset;
            
            yield return GameEntry.ui.OpenUI(UIType.NightForest);
            yield return FadeOut();
        }

        protected override void OnEscape(params object[] args)
        {
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameEntry.ui.CloseAllUI(true);
            yield return sceneAsset.UnloadAsync();
            yield return base.Leave();
        }
    }
}