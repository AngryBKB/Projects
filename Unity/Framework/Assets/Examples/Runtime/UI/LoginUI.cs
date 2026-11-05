using Framework.Core;
using UnityEngine.UI;
using Framework.Core.Game;
using Cysharp.Threading.Tasks;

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
        private string token;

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

            if (GameEntry.settings.HasKey(Keys.Player_Token.WithApplicationPath()))
            {
                token = GameEntry.settings.GetString(Keys.Player_Token.WithApplicationPath());
                accountIf.text = GameEntry.settings.GetString(Keys.Player_Account.WithApplicationPath());
                passwordIf.text = "00000000";
            }
            
            accountIf.onValueChanged.AddListener(_ => token = null);
            passwordIf.onValueChanged.AddListener(_ => token = null);
        }

        private void Connect()
        {
            if (string.IsNullOrEmpty(token))
            {
                if (string.IsNullOrEmpty(accountIf.text))
                {
                    FloatingTextUI.ShowFloatingTextByKey("Account_Input_Empty");
                    return;
                }

                if (string.IsNullOrEmpty(passwordIf.text))
                {
                    FloatingTextUI.ShowFloatingTextByKey("Password_Input_Empty");
                    return;
                }
            }
            
            enterBtn.interactable = false;
            Player.current.GetComponent<ClientConnection>().BeginFreshLogin();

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
            BindSessionEvent();
        }

        private static void Skip()
        {
            LoginProcedure.OnLoginLocal();
        }

        private void OnConnect()
        {
            UnbindSessionEvent();
            Login();
        }

        private void OnDisconnect()
        {
            if (this == null)
            {
                return;
            }
            
            UnbindSessionEvent();
            //GameEntry.net.Close();

            enterBtn.interactable = true;
            FloatingTextUI.ShowFloatingTextByKey("Server_connect_failed");
        }

        private void Login()
        {
            LoginAsync().ForgetWithLog(nameof(Login));
        }

        private async UniTask LoginAsync()
        {
            var c2s_login = new C2S_Login();
            var account = accountIf.text;
            var password = passwordIf.text;
            var useToken = !string.IsNullOrEmpty(token);
            if (useToken)
            {
                c2s_login.token = token;
            }
            else
            {
                c2s_login.account = account;
                c2s_login.password = password;
            }

            var sessionComponent = Player.current.session;
            var s2c_login = await sessionComponent.Call(c2s_login) as S2C_Login;
            if (s2c_login.IsSuccess())
            {
                if (!useToken && !string.IsNullOrEmpty(s2c_login.token))
                {
                    GameEntry.settings.SetString(Keys.Player_Account.WithApplicationPath(), account);
                    GameEntry.settings.SetString(Keys.Player_Token.WithApplicationPath(), s2c_login.token);
                }

                GameEntry.settings.SetString(Keys.Player_IP.WithApplicationPath(), ipIf.text);
                GameEntry.settings.SetString(Keys.Player_Port.WithApplicationPath(), portIf.text);
                int.TryParse(portIf.text, out var savedPort);
                Player.current.GetComponent<ClientConnection>().CompleteLogin(s2c_login.reconnectToken, ipIf.text, savedPort);

                LoginProcedure.OnLoginSuccess(s2c_login);
            }
            else
            {
                if (useToken)
                {
                    GameEntry.settings.DeleteKey(Keys.Player_Account.WithApplicationPath());
                    GameEntry.settings.DeleteKey(Keys.Player_Token.WithApplicationPath());
                    
                    token = null;
                    accountIf.text = "";
                    passwordIf.text = "";
                }
                
                sessionComponent.Close();
                enterBtn.interactable = true;
            }
        }

        private void BindSessionEvent()
        {
            var session = Player.current.session;
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
        }

        private void UnbindSessionEvent()
        {
            var session = Player.current.session;
            session.onConnect -= OnConnect;
            session.onDisconnect -= OnDisconnect;
        }

        private void OnDestroy()
        {
            UnbindSessionEvent();
        }
    }
}
