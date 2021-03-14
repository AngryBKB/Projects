using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine.UI;

namespace Examples
{
    public class LoginPanel : Panel
    {
        private Button enterBtn;

        protected override void OnInit()
        {
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            enterBtn.AddListener(() =>
            {
                enterBtn.interactable = false;
                StartGame().Forget();
            });
        }

        private async UniTaskVoid StartGame()
        {
            await SceneManager.Instance.LoadScene(new MainScene());
            CloseSelf();
        }
    }
}