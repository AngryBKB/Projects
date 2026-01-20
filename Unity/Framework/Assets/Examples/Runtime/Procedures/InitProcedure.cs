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

            var operations = new OperationContainer();
            op = GameEntry.ui.OpenUI(UIType.NetworkReconnecting);
            op.locked = true;
            operations.Add(op);
            
            op = GameEntry.ui.OpenUI(UIType.Confirm);
            op.locked = true;
            operations.Add(op);
            
            op = GameEntry.ui.OpenUI(UIType.FloatingText);
            op.locked = true;
            operations.Add(op);
            
            op = GameEntry.ui.OpenUI(UIType.Fading);
            op.locked = true;
            operations.Add(op);

            yield return operations;
            operations.Dispose();
            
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