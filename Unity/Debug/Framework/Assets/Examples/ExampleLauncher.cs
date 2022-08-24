using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class ExampleLauncher : Launcher
    {
        protected override async UniTaskVoid StartGame()
        {
            await Game.Instance.StartGame();
            await GameEntry.scene.LoadScene<LoginScene>();
            Destroy(gameObject);
        }
    }
}