using System.Collections;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core.Extention;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class LoginProcedure : ExampleProcedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            GameEntry.procedure.ClearDatas();
            yield return GameEntry.ui.OpenUI(UIType.Login);
            if (GameEntry.procedure.last is InitProcedure)
            {
                GameEntry.sound.PlaySound(1);
                if (GameEntry.settings.TryGetFloat(Keys.ScreenHorizontalOffset, out var value))
                {
                    GameEntry.ui.offset = new Vector4(value, value, 0, 0);
                }
                
                var groups = GameEntry.config.GetAll<SoundGroupConfig>();
                foreach (var group in groups)
                {
                    var key = string.Format(Keys.SoundVolume, (SoundGroupType)group.ID);
                    if (GameEntry.settings.TryGetFloat(key, out var volume))
                    {
                        GameEntry.sound.SetVolume(group.ID, volume);
                    }
                }
            }
            else
            {
                yield return FadeOut();
            }

            Network.current.netTime.timeZone = 8;
            GameEntry.net.Setup();
            Player.Setup();
        }

        public static async void OnLoginSuccess(S2C_Login s2c_login)
        {
            Network.current.netTime.clientTime = s2c_login.time;
            Player.current.InitFromServer(s2c_login.player);
            Player.current.GetComponent<PingComponent>().Start();

            ChatManager.Instance.TryPullChatDatasFromServer();
            var c2s_getRoom = new C2S_GetRoom();
            var s2c_getRoom = await Player.current.session.Call(c2s_getRoom) as S2C_GetRoom;
            if (s2c_getRoom.IsSuccess() && !string.IsNullOrEmpty(s2c_getRoom.ip) && s2c_getRoom.port > 0)
            {
                RoomManager.Instance.EnterRoom(s2c_getRoom.roomData);
                LockstepManager.Instance.Connect(s2c_getRoom.ip, s2c_getRoom.port);
            }
            else
            {
                OpenMainProcedure();
            }
        }

        public static void OnLoginLocal()
        {
            Player.current.InitLocalInfo();
            OpenMainProcedure();
        }
        
        private static void OpenMainProcedure()
        {
            GameEntry.procedure.Change<MainProcedure>();
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameEntry.ui.CloseAllUI(true);
            yield return base.Leave();
        }

        public static async UniTaskVoid ExitTo()
        {
            await GameEntry.procedure.Change<ExitProcedure>();
            await GameEntry.procedure.Change<LoginProcedure>();
        }
    }
}