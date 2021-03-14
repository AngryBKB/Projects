using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples
{
    public class ExampleLauncher : Launcher
    {
        protected override async UniTaskVoid StartGame()
        {
            Game.Instance.StartGame();
            await SceneManager.Instance.LoadScene(new LoginScene());
            Destroy(gameObject);
        }
    }
}