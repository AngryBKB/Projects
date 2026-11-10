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
            GameContext.procedure.ClearDatas();
            yield return GameContext.ui.OpenUI(UIType.Login);
            if (GameContext.procedure.last is InitProcedure)
            {
                GameContext.sound.PlaySound(1);
                if (GameContext.settings.TryGetFloat(Keys.ScreenHorizontalOffset, out var value))
                {
                    GameContext.ui.offset = new Vector4(value, value, 0, 0);
                }
                
                var groups = GameContext.config.GetAll<SoundGroupConfig>();
                foreach (var group in groups)
                {
                    var key = string.Format(Keys.SoundVolume, (SoundGroupType)group.ID);
                    if (GameContext.settings.TryGetFloat(key, out var volume))
                    {
                        GameContext.sound.SetVolume(group.ID, volume);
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
            GameContext.net.Setup();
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
            GameContext.procedure.Change<MainProcedure>();
        }

        public override IEnumerator Leave()
        {
            yield return FadeIn();
            GameContext.ui.CloseAllUI(true);
            yield return base.Leave();
        }

        public static void ExitTo()
        {
            ExitToAsync().ForgetWithLog(nameof(ExitTo));
        }

        private static async UniTask ExitToAsync()
        {
            await GameContext.procedure.Change<ExitProcedure>();
            await GameContext.procedure.Change<LoginProcedure>();
        }
    }
}
