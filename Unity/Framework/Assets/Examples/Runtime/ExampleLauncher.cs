using System.Collections;
using Framework.Core;

namespace Examples
{
    public class ExampleLauncher : Launcher
    {
        protected override IEnumerator StartGame()
        {
            yield return Game.Instance.StartGame();
            yield return GameEntry.procedure.Change<InitProcedure>();
            yield return GameEntry.procedure.Change<LoginProcedure>();
            
            ClearAssets();
            yield return GameEntry.assets.UnloadUnusedAssets();
            
            Destroy(gameObject);
        }
    }
}