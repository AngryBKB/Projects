using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class LoginPanel : UI
    {
        private Text versionTxt;
        private Button enterBtn;

        protected override void OnInit()
        {
            versionTxt = transform.Find("version").GetComponent<Text>();
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();

            versionTxt.text = GameEntry.localization.Get("version", GameEntry.assets.GetVersion(), Application.version);
            enterBtn.AddListener(() =>
            {
                enterBtn.interactable = false;
                StartGame().Forget();
            });
        }

        private async UniTaskVoid StartGame()
        {
            await GameEntry.procedure.Change<MainProcedure>();
            //CloseSelf();
        }
    }
}