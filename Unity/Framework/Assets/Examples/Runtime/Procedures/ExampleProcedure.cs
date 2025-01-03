using System.Collections;
using DG.Tweening;
using Framework.Core;
using Framework.Core.Extention;
using Framework.Logger;
using Framework.Core.Game;

namespace Examples
{
    public abstract class ExampleProcedure : Procedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            Log.Debug("enter {0}", GetType().FullName);
            GameApplication.events.Add(EventType.OnEscape, OnEscape);
            GameApplication.events.Add(EventType.OnNetCall, OnNetCall);
            GameApplication.events.Add(EventType.OnNetResponse, OnNetResponse);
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
                var config = GameEntry.config.Get<NetErrorConfig>(error);
                var str = GameEntry.localization.Get(config.Tip);
                Confirm.Show(str);
            }
        }

        public override IEnumerator Leave()
        {
            Log.Debug("leave {0}", GetType().FullName);
            DOTween.KillAll();
            GameApplication.events.Remove(EventType.OnEscape, OnEscape);
            GameApplication.events.Remove(EventType.OnNetCall, OnNetCall);
            GameApplication.events.Remove(EventType.OnNetResponse, OnNetResponse);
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
            
            var fading = op.Cast<FadingUI>();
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
            
            var fading = op.Cast<FadingUI>();
            yield return fading.FadeOut();
            GameEntry.ui.enableEscape = true;
        }
    }
}