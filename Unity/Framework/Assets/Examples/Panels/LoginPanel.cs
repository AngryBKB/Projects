using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine.UI;
using Framework.Extention;

namespace Examples
{
    public class LoginPanel : UI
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
            await GameEntry.procedure.Change<MainProcedure>();
            CloseSelf();
        }
    }
}