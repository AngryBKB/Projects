using System.Collections;
using Framework.Core;
using Framework.Extention;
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
            if (GameEntry.procedure.last == null)
            {
                GameEntry.sound.PlaySound(1);
                var op = GameEntry.ui.OpenUI(UIType.Loading);
                op.locked = true;
                yield return op;
                
                if (GameEntry.settings.HasKey(SettingsKey.ScreenHorizontalOffset))
                {
                    var value = GameEntry.settings.GetFloat(SettingsKey.ScreenHorizontalOffset);
                    GameEntry.ui.offset = new Vector4(value, value, 0, 0); //GameEntry.settings.GetFloat(SettingsKey.ScreenHorizontalOffset);
                }
            
                var groups = GameEntry.config.GetAll<SoundGroupConfig>();
                foreach (var group in groups)
                {
                    var key = string.Format(SettingsKey.SoundVolume, group.ID);
                    if (GameEntry.settings.HasKey(key))
                    {
                        var volume = GameEntry.settings.GetFloat(key);
                        GameEntry.sound.SetVolume(group.ID, volume); 
                    }
                }
            }
            else
            {
                yield return FadeOut();
            }
            
            GameEntry.ui.enableEscape = true;
        }

        public override IEnumerator Leave()
        {
            GameEntry.ui.enableEscape = false;
            yield return FadeIn();
            GameEntry.ui.CloseAllUI(true);
            yield return base.Leave();
        }
    }
}