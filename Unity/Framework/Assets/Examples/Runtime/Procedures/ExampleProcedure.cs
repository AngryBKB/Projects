using System.Collections;
using DG.Tweening;
using Framework.Core;
using Framework.Core.Extention;
using Framework.Logger;

namespace Examples
{
    public abstract class ExampleProcedure : Procedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            Log.Debug($"enter {GetType().FullName}");
            Game.events.Add(EventType.OnEscape, OnEscape);
            Game.events.Add(EventType.OnNetCall, OnNetCall);
            Game.events.Add(EventType.OnNetResponse, OnNetResponse);
        }
        
        protected virtual void OnEscape(params object[] args)
        {
            GameEntry.ui.OpenUI(UIType.QuitApp);
        }

        protected virtual void OnNetCall(params object[] args)
        {
            
        }

        protected virtual void OnNetResponse(params object[] args)
        {
            var response = (IResponse)args[0];
            var error = response.error;
            if (error != 0)
            {
                var op = GameEntry.ui.OpenUI(UIType.Confirm);
                var panel = op.Cast<ConfirmPanel>();
                var str = GameEntry.localization.Get($"MessageError_{error}");
                panel.Show(str);
            }
        }

        public override IEnumerator Leave()
        {
            Log.Debug($"leave {GetType().FullName}");
            DOTween.KillAll();
            Game.events.Remove(EventType.OnEscape, OnEscape);
            Game.events.Remove(EventType.OnNetCall, OnNetCall);
            Game.events.Remove(EventType.OnNetResponse, OnNetResponse);
            yield return base.Leave();
        }

        protected static IEnumerator FadeIn()
        {
            GameEntry.ui.enableEscape = false;
            var op = GameEntry.ui.OpenUI(UIType.Fading);
            yield return op;
            if (op.isError)
            {
                yield break;
            }
            
            var fading = op.Cast<FadingPanel>();
            yield return fading.FadeIn();
        }

        protected static IEnumerator FadeOut()
        {
            var op = GameEntry.ui.OpenUI(UIType.Fading);
            yield return op;
            if (op.isError)
            {
                yield break;
            }
            
            var fading = op.Cast<FadingPanel>();
            yield return fading.FadeOut();
            GameEntry.ui.enableEscape = true;
        }
    }
}