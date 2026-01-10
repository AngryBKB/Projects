using System.Collections;
using Framework.Core;
using Framework.Core.Extention;
using Framework.Core.Game;
using UnityEngine;

namespace Examples
{
    public class InitProcedure : ExampleProcedure
    {
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            var op = GameEntry.ui.OpenUI(UIType.Init);
            yield return op;

            var initPanel = op.Cast<InitUI>();

            op = GameEntry.ui.OpenUI(UIType.Confirm);
            op.locked = true;
            yield return op;
            
            op = GameEntry.ui.OpenUI(UIType.FloatingText);
            op.locked = true;
            yield return op;
            
            op = GameEntry.ui.OpenUI(UIType.Fading);
            op.locked = true;
            yield return op;

            var time = 0f;
            while (time <= 1)
            {
                time += Time.deltaTime * 1.5f;
                initPanel.SetProgress(time);
                yield return null;
            }

            GameEntry.ui.CloseUI(UIType.Init, true);
        }

        public override void Start()
        {
            var operation = GameEntry.procedure.Change<LoginProcedure>();
            operation.OnComplete += _ =>
            {
                var launcher = Object.FindObjectOfType<Launcher>();
                if (launcher != null)
                {
                    launcher.Close();
                }
            };
        }
    }
}