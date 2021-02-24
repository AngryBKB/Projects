using Framework.Core;

namespace Examples {
    public class Launcher : Framework.Core.Launcher {
        protected override void StartGame() {
            base.StartGame();
            Game.Instance.LoadScene(new TestScene());
        }
    }
}