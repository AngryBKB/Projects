using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class ExampleLauncher : Launcher
    {
        protected override void StartGame()
        {
            base.StartGame();
            SceneManager.Instance.LoadScene(new MainScene()).Forget();
        }
    }
}