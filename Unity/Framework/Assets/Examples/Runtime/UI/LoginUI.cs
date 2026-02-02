using Framework.Core;
using UnityEngine.UI;
using Framework.Core.Game;

namespace Examples
{
    public class LoginUI : UIBase
    {
        private Button fixBtn;
        private Button enterBtn;
        private Button skipBtn;
        private Text versionTxt;
        private InputField ipIf;
        private InputField portIf;
        private InputField accountIf;
        private InputField passwordIf;

        protected override void OnInit()
        {
            fixBtn = transform.Find("fixBtn").GetComponent<Button>();
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            skipBtn = transform.Find("skipBtn").GetComponent<Button>();
            versionTxt = transform.Find("version").GetComponent<Text>();
            ipIf = transform.Find<InputField>("account/ipIf");
            portIf = transform.Find<InputField>("account/portIf");
            accountIf = transform.Find("account/accountIf").GetComponent<InputField>();
            passwordIf = transform.Find("account/passwordIf").GetComponent<InputField>();

            fixBtn.AddListener(() =>
            {
                Confirm.Show(GameEntry.localization.Get("FixTip"), state =>
                {
                    if (state == XConfirmState.Confirm)
                    {
                        Assets.current.DeleteDownloadAssets();
                        GameApplication.TryQuitGame();
                    }
                });
            });
            
            enterBtn.AddListener(Connect);
            skipBtn.AddListener(Skip);
            
            versionTxt.text = GameEntry.localization.Get("version", Assets.current.GetVersion(), SystemHelper.appVersion);
            if (GameEntry.settings.TryGetString(Keys.Player_IP.WithApplicationPath(), out var ip))
            {
                ipIf.text = ip;
            }

            if (GameEntry.settings.TryGetString(Keys.Player_Port.WithApplicationPath(), out var port))
            {
                portIf.text = port;
            }
            
            accountIf.text = GameEntry.settings.GetString(Keys.Player_Account.WithApplicationPath());
            passwordIf.text = GameEntry.settings.GetString(Keys.Player_Password.WithApplicationPath());
        }

        private void Connect()
        {
            var account = accountIf.text;
            if (string.IsNullOrEmpty(account))
            {
                FloatingTextUI.ShowFloatingTextByKey("Account_Input_Empty");
                return;
            }

            var password = passwordIf.text;
            if (string.IsNullOrEmpty(password))
            {
                FloatingTextUI.ShowFloatingTextByKey("Password_Input_Empty");
                return;
            }
            
            enterBtn.interactable = false;

            var ip = ipIf.text;
            int.TryParse(portIf.text, out var port);

            ISession session;
            if (!string.IsNullOrEmpty(ip) && port > 0)
            {
                session = GameEntry.net.ConnectWith(ip, port);
            }
            else
            {
                session = GameEntry.net.Connect();
            }
            
            Player.current.session.SetSession(session);
            BindConnectEvent();
        }

        private static void Skip()
        {
            LoginProcedure.OnLoginLocal();
        }

        private void OnConnect()
        {
            UnbindConnectEvent();

            //GameEntry.net.SetSerializerAndDispatcher(new MessageSerializer(), new MessageDispatcher());
            Login(accountIf.text, passwordIf.text);
        }

        private void OnDisconnect()
        {
            if (this == null)
            {
                return;
            }
            
            UnbindConnectEvent();

            enterBtn.interactable = true;
            FloatingTextUI.ShowFloatingTextByKey("Server_connect_failed");
        }

        private async void Login(string account, string password)
        {
            var c2s_login = new C2S_Login();
            c2s_login.account = account;
            c2s_login.password = password;
            //c2s_login.type = 1;
            var sessionComponent = Player.current.session;
            var s2c_login = await sessionComponent.Call(c2s_login) as S2C_Login;
            if (s2c_login.IsSuccess())
            {
                GameEntry.settings.SetString(Keys.Player_Account.WithApplicationPath(), account);
                GameEntry.settings.SetString(Keys.Player_Password.WithApplicationPath(), password);
                GameEntry.settings.SetString(Keys.Player_IP.WithApplicationPath(), ipIf.text);
                GameEntry.settings.SetString(Keys.Player_Port.WithApplicationPath(), portIf.text);

                LoginProcedure.OnLoginSuccess(s2c_login);
            }
            else
            {
                sessionComponent.Close();
                enterBtn.interactable = true;
            }
        }

        private void BindConnectEvent()
        {
            var session = Player.current.session;
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
        }

        private void UnbindConnectEvent()
        {
            var session = Player.current.session;
            session.onConnect -= OnConnect;
            session.onDisconnect -= OnDisconnect;
        }

        private void OnDestroy()
        {
            UnbindConnectEvent();
        }
    }
}