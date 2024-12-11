using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class LoginUI : UIBase
    {
        private Button fixBtn;
        private Button enterBtn;
        private Button skipBtn;
        private Text versionTxt;
        private InputField accountIf;
        private InputField passwordIf;

        protected override void OnInit()
        {
            fixBtn = transform.Find("fixBtn").GetComponent<Button>();
            enterBtn = transform.Find("Enter/enterBtn").GetComponent<Button>();
            skipBtn = transform.Find("skipBtn").GetComponent<Button>();
            versionTxt = transform.Find("version").GetComponent<Text>();
            accountIf = transform.Find("account/accountIf").GetComponent<InputField>();
            passwordIf = transform.Find("account/passwordIf").GetComponent<InputField>();

            fixBtn.AddListener(() =>
            {
                Confirm.Show(GameEntry.localization.Get("FixTip"), state =>
                {
                    if (state == XConfirmState.Confirm)
                    {
                        GameEntry.assets.DeleteDownloadAssets();
                        Game.Instance.QuitGame();
                    }
                });
            });
            
            enterBtn.AddListener(Connect);
            skipBtn.AddListener(Skip);
            
            versionTxt.text = GameEntry.localization.Get("version", GameEntry.assets.GetVersion(), Application.version);
            accountIf.text = GameEntry.settings.GetString(GetKey(Settings.Key.Player_Account));
            passwordIf.text = GameEntry.settings.GetString(GetKey(Settings.Key.Player_Password));
        }

        private void Connect()
        {
            var account = accountIf.text;
            if (string.IsNullOrEmpty(account))
            {
                return;
            }

            var password = passwordIf.text;
            if (string.IsNullOrEmpty(password))
            {
                return;
            }
            
            enterBtn.interactable = false;
            GameEntry.net.Setup();
            var session = GameEntry.net.Connect();
            
            session.onConnect += OnConnect;
            session.onDisconnect += OnDisconnect;
            Player.current.session.SetSession(session);
        }

        private void Skip()
        {
            Player.current.InitLocalInfo();
            StartGame().Forget();
        }

        private void OnConnect()
        {
            var sessionComponent = Player.current.session;
            sessionComponent.onConnect -= OnConnect;
            sessionComponent.onDisconnect -= OnDisconnect;

            GameEntry.net.SetSerializerAndDispatcher(new MessageSerializer(), new MessageDispatcher());
            Login(accountIf.text, passwordIf.text);
        }

        private void OnDisconnect()
        {
            if (this == null)
            {
                return;
            }
            
            var sessionComponent = Player.current.session;
            sessionComponent.onConnect -= OnConnect;
            sessionComponent.onDisconnect -= OnDisconnect;

            enterBtn.interactable = true;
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
                GameEntry.settings.SetString(GetKey(Settings.Key.Player_Account), account);
                GameEntry.settings.SetString(GetKey(Settings.Key.Player_Password), password);
                
                Player.current.Parse(s2c_login);
                Player.current.GetComponent<PingComponent>().Start();
                
                var c2s_getRoom = new C2S_GetRoom();
                var s2c_getRoom = await sessionComponent.session.Call(c2s_getRoom) as S2C_GetRoom;
                if (s2c_getRoom.IsSuccess())
                {
                    if (!string.IsNullOrEmpty(s2c_getRoom.ip) && s2c_getRoom.port > 0)
                    {
                        LockstepManager.Instance.Connect(s2c_getRoom.ip, s2c_getRoom.port);
                    }
                    else
                    {
                        RoomManager.Instance.EnterRoom(s2c_getRoom.roomData);
                    }
                }
                else
                {
                    StartGame().Forget();
                }
            }
            else
            {
                sessionComponent.Close();
                enterBtn.interactable = true;
            }
        }

        private static string GetKey(string key)
        {
#if UNITY_EDITOR
            return Application.dataPath + key;
#else
            return key;
#endif
        }

        private static async UniTaskVoid StartGame()
        {
            await GameEntry.procedure.Change<MainProcedure>();
            //CloseSelf();
        }
    }
}