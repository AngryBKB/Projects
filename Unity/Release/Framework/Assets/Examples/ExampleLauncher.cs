using Framework.Core;

namespace Examples
{
    public class ExampleLauncher : Launcher
    {
        protected override async void StartGame()
        {
            Game.Instance.StartGame();
            await SceneManager.Instance.LoadScene(new MainScene());
            Destroy(gameObject);
        }
    }
}