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
        private InputField accountIf;
        private InputField passwordIf;

        protected override void OnInit()
        {
            fixBtn = transform.Find("fixBtn").GetComponent<Button>();
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            versionTxt = transform.Find("version").GetComponent<Text>();
            accountIf = transform.Find("account/accountIf").GetComponent<InputField>();
            passwordIf = transform.Find("account/passwordIf").GetComponent<InputField>();

            fixBtn.AddListener(() =>
            {
                Confirm.Show(GameEntry.localization.Get("FixTip"), state =>
                {
                    if (state == XConfirmState.Confirm)
                    {
                        
                    }
                });
            });
            
            enterBtn.AddListener(Connect);
            
            versionTxt.text = GameEntry.localization.Get("version", GameEntry.assets.GetVersion(), Application.version);
            accountIf.text = GameEntry.settings.GetString(Settings.Key.Player_Account);
            passwordIf.text = GameEntry.settings.GetString(Settings.Key.Player_Password);
        }

        private void Connect()
        {
            var account = accountIf.text;
            var password = passwordIf.text;

            if (string.IsNullOrEmpty(account))
            {
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                return;
            }
            
            enterBtn.interactable = false;
            GameEntry.net.Connect();
            GameEntry.net.onConnect += OnConnect;
        }

        private void OnConnect()
        {
            GameEntry.net.onConnect -= OnConnect;
            
            var session = GameEntry.net.session;
            session.SetMessageSerializer(new MessageSerializer());
            session.SetMessageDispatcher(new MessageDispatcher());

            Login(accountIf.text, passwordIf.text);
        }

        private async void Login(string account, string password)
        {
            var c2s_login = new C2S_Login();
            c2s_login.account = account;
            c2s_login.password = password;
            //c2s_login.type = 1;
            var s2c_login = await GameEntry.net.Call(c2s_login) as S2C_Login;
            if (s2c_login.error == 0)
            {
                PlayerModel.instance.SetPlayer(s2c_login.player);
                GameEntry.settings.SetString(Settings.Key.Player_Account, account);
                GameEntry.settings.SetString(Settings.Key.Player_Password, password);
                StartGame().Forget();
            }

            enterBtn.interactable = true;
        }

        private async UniTaskVoid StartGame()
        {
            await GameEntry.procedure.Change<MainProcedure>();
            //CloseSelf();
        }
    }
}