using Cysharp.Threading.Tasks;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class LoginPanel : UI
    {
        private Button fixBtn;
        private Button enterBtn;
        private Text versionTxt;

        protected override void OnInit()
        {
            fixBtn = transform.Find("fixBtn").GetComponent<Button>();
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            versionTxt = transform.Find("version").GetComponent<Text>();

            fixBtn.AddListener(() =>
            {
                Confirm.Show(GameEntry.localization.Get("FixTip"), state =>
                {
                    if (state == XConfirmState.Confirm)
                    {
                        
                    }
                });
            });
            
            enterBtn.AddListener(() =>
            {
                enterBtn.interactable = false;
                StartGame().Forget();
            });
            
            versionTxt.text = GameEntry.localization.Get("version", GameEntry.assets.GetVersion(), Application.version);
        }

        private async UniTaskVoid StartGame()
        {
            await GameEntry.procedure.Change<MainProcedure>();
            //CloseSelf();
        }
    }
}