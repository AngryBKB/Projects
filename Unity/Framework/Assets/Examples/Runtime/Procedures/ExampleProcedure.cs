using System.Collections;
using Framework.Core;
using Framework.Core.Extension;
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
            GlobalEvent.Subscribe<UIEscapeEvent>(OnEscape);
        }
        
        protected virtual void OnEscape(in UIEscapeEvent arg)
        {
            GameContext.ui.OpenUI(UIType.QuitApp);
        }
        
        public override IEnumerator Leave()
        {
            Log.DebugFormat("leave {0}", GetType().FullName);
            GlobalEvent.Unsubscribe<UIEscapeEvent>(OnEscape);
            yield return base.Leave();
        }

        protected static IEnumerator FadeIn()
        {
            GameContext.ui.AddMaskEscapeCount();
            if (GameContext.ui.GetUI(UIType.Fading, out var ui))
            {
                var fading = (FadingUI)ui;
                yield return fading.FadeIn();
            }
        }

        protected static IEnumerator FadeOut()
        {
            if (GameContext.ui.GetUI(UIType.Fading, out var ui))
            {
                var fading = (FadingUI)ui;
                yield return fading.FadeOut();
            }
            
            GameContext.ui.RemoveMaskEscapeCount();
        }
    }
}