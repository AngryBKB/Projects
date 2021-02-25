using Cysharp.Threading.Tasks;
using Framework.Core;

namespace Examples {
    public class Launcher : Framework.Core.Launcher {
        protected override void StartGame() {
            base.StartGame();
            SceneManager.Instance.LoadScene(new TestScene()).Forget();
        }
    }
}