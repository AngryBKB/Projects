using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using Examples.Lockstep;
using Framework.Core;
using Framework.Core.Extension;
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

            var now = DateTimeOffset.Now;
            Network.current.netTime.SyncTime(now.ToUnixTimeMilliseconds() / 1000d);
            Network.current.netTime.SetTimeZone(now.Offset);
            GameEntry.net.Setup();
            Player.Setup();
        }

        public static void OnLoginSuccess(S2C_Login s2c_login)
        {
            OnLoginSuccessAsync(s2c_login).ForgetWithLog(nameof(OnLoginSuccess));
        }

        private static async UniTask OnLoginSuccessAsync(S2C_Login s2c_login)
        {
            Network.current.netTime.SyncTime(s2c_login.time);
            Network.current.netTime.SetTimeZoneFromTicks(s2c_login.timeZoneFromTicks);
            Player.current.InitFromServer(s2c_login.player);
            Player.current.GetComponent<PingComponent>().Start();

            await GameDatabaseContainer.Instance.OnEnterGame();

            if (!RoomManager.Instance.CheckEnterGame())
            {
                OpenMainProcedure();
            }
        }

        public static void OnLoginLocal()
        {
            Player.current.InitLocalInfo();
            RoomManager.Instance = SingletonCreator.CreateInstance<RoomManager>();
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

        public static void ExitTo()
        {
            ExitToAsync().ForgetWithLog(nameof(ExitTo));
        }

        private static async UniTask ExitToAsync()
        {
            await GameEntry.procedure.Change<ExitProcedure>();
            await GameEntry.procedure.Change<LoginProcedure>();
        }
    }
}
