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
            Log.DebugFormat("enter {0}", GetType().FullName);
            GameApplication.events.Add(UIEventType.OnEscape, OnEscape);
            GameApplication.events.Add(NetEventType.OnNetCall, OnNetCall);
            GameApplication.events.Add(NetEventType.OnNetResponse, OnNetResponse);
            GameApplication.events.Add(NetEventType.OnNetSend, OnNetSend);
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

        protected virtual void OnNetSend(params object[] args)
        {
            
        }
        
        public override IEnumerator Leave()
        {
            Log.DebugFormat("leave {0}", GetType().FullName);
            DOTween.KillAll();
            GameApplication.events.Remove(UIEventType.OnEscape, OnEscape);
            GameApplication.events.Remove(NetEventType.OnNetCall, OnNetCall);
            GameApplication.events.Remove(NetEventType.OnNetResponse, OnNetResponse);
            GameApplication.events.Remove(NetEventType.OnNetSend, OnNetSend);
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