using System.Collections;
using DG.Tweening;
using Framework.Core;
using Framework.Extention;

namespace Examples
{
    public abstract class ExampleProcedure : Procedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            Log.Debug($"enter {GetType().FullName}");
            Game.events.Add(EventType.OnEscape, OnEscape);
        }
        
        protected virtual void OnEscape(params object[] args)
        {
            GameEntry.ui.OpenUI(UIType.QuitApp);
        }

        public override IEnumerator Leave()
        {
            Log.Debug($"leave {GetType().FullName}");
            DOTween.KillAll();
            Game.events.Remove(EventType.OnEscape, OnEscape);
            yield return base.Leave();
        }

        protected static IEnumerator FadeIn()
        {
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
        }
    }
}