using System.Collections;
using Cysharp.Threading.Tasks;
using Framework.Core;
using Framework.Core.Extention;
using UnityEngine;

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
                if (GameEntry.settings.HasKey(Settings.Key.ScreenHorizontalOffset))
                {
                    var value = GameEntry.settings.GetFloat(Settings.Key.ScreenHorizontalOffset);
                    GameEntry.ui.offset = new Vector4(value, value, 0, 0);
                }
                
                var groups = GameEntry.config.GetAll<SoundGroupConfig>();
                foreach (var group in groups)
                {
                    var key = string.Format(Settings.Key.SoundVolume, group.ID);
                    if (GameEntry.settings.HasKey(key))
                    {
                        var volume = GameEntry.settings.GetFloat(key);
                        GameEntry.sound.SetVolume(group.ID, volume);
                    }
                }
                
                MessageTypeHelper.Init();
                Lockstep.CommandTypeHelper.Init();
                Lockstep.LockstepServerLocalListener.Init();
            }
            else
            {
                yield return FadeOut();
            }

            var player = new Player
            {
                time =
                {
                    timeZone = 8
                }
            };
            
            Player.current = player;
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